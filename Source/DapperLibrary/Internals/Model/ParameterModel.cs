#pragma warning disable CS8620

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using Dapper;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary;

internal class ParameterModel: IParameterModel
{
    // Pattern: {index[:[parameterName]][:direction][,DbType(size|precision,scale)]}
    private const string RegExCore = "(\\d+)(?:\\:\\[([\\w]+)\\])?(?::([\\w-]+))?(?:,\\s*([\\w]+)(?:\\((\\d+)(?:\\s*,\\s*(\\d+))?\\))?)?";

    private const string RegExValue =
        $@"\{{{RegExCore}\}}";

    internal ParameterModel()
    {
    }

    public string ParameterPrefix { get; set; } = "@";
    public string ParameterName { get; set; } = "Par";
    public bool AddIndex { get; set; } = true;

    /// <summary>
    /// True for the providers that bind a bare <c>?</c> by position (ODBC, OLE DB). Every placeholder
    /// then becomes one marker and one parameter of its own, in the order it appears in the text.
    /// </summary>
    internal bool IsPositional => !AddIndex && ParameterPrefix == "?";

    /// <summary>
    /// The prefix generated INSERT/UPDATE/DELETE statements name their parameters with. A positional
    /// provider keeps the <c>@</c> those statements always used, because they bind by source column.
    /// </summary>
    internal string StatementParameterPrefix => IsPositional ? "@" : ParameterPrefix;

    /// <summary>
    /// Takes the conventions the provider factory configured. Only the conventions are copied: the
    /// factories' own <c>PrepareCommandParameters</c> do not understand the full placeholder grammar.
    /// </summary>
    internal void CopyConventionsFrom(IParameterModel? source)
    {
        // A factory that never configured its model (a test double, typically) leaves the defaults.
        if (source == null || string.IsNullOrEmpty(source.ParameterPrefix))
        {
            return;
        }

        ParameterPrefix = source.ParameterPrefix;
        AddIndex = source.AddIndex;
        if (!string.IsNullOrEmpty(source.ParameterName))
        {
            ParameterName = source.ParameterName;
        }
    }

    public Func<IDatabaseModel, IDbCommand, string, object?[]?, string> PrepareCommandParameters
    {
        get => field ??= DefaultPrepareCommandParameters;
        set;
    }

    public string DefaultPrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand,
        string commandText, object?[]? values)
    {
        commandText = EscapeParameterPatterns(commandText);
        commandText = RepalaceAnonymousParameters(commandText);
        if ((values?.Length ?? 0) == 0)
        {
            (commandText, values) = CacheUtility.Instance.GetValueFromCache(commandText,
                () => databaseModel.SqlProcessor?.ProcessSql(commandText,
                                                             dbCommand.GetType().Namespace!,
                                                             true)) ?? (commandText, new object[0]);
        }
        var matches = Regex.Matches(commandText, RegExValue, RegexOptions.IgnoreCase);
        var parameters = new Dictionary<int, DbParameter>();
        var positionalIndexes = new HashSet<int>();
        var allNamed = true;

        foreach (Match match in matches)
        {
            var index = int.Parse(match.Groups[1].Value);
            allNamed &= match.Groups[2].Success;

            // Positional providers get one parameter per occurrence, keyed by position in the text.
            var key = IsPositional ? parameters.Count : index;
            var customName = IsPositional
                ? PositionalName(index, key, positionalIndexes)
                : match.Groups[2].Success ? match.Groups[2].Value : $"{ParameterName}{index}";

            var directionText = match.Groups[3].Success ? match.Groups[3].Value : "in";
            var dbTypeText = match.Groups[4].Success ? match.Groups[4].Value : null;
            var sizeText = match.Groups[5].Success ? match.Groups[5].Value : null;
            var scaleText = match.Groups[6].Success ? match.Groups[6].Value : null;

            var dbParameter = (DbParameter)dbCommand.CreateParameter();
            dbParameter.ParameterName = IsPositional ? customName : $"{ParameterPrefix}{customName}";
            dbParameter.Direction = GetParameterDirection(directionText);

            var dbType = ParseDbType(dbTypeText);
            if (dbType.HasValue)
            {
                dbParameter.DbType = dbType.Value;
            }

            if (!string.IsNullOrEmpty(sizeText) && string.IsNullOrEmpty(scaleText))
            {
                if (int.TryParse(sizeText, out var size))
                {
                    dbParameter.Size = size;
                }
            }
            else if (!string.IsNullOrEmpty(sizeText) && !string.IsNullOrEmpty(scaleText))
            {
                if (dbParameter is IDbDataParameter dataParam &&
                    byte.TryParse(sizeText, out var precision) &&
                    byte.TryParse(scaleText, out var scale))
                {
                    dataParam.Precision = precision;
                    dataParam.Scale = scale;
                }
            }

            if (dbParameter.Direction != ParameterDirection.Output && index < (values?.Length ?? 0))
            {
                dbParameter.Value = values![index] ?? DBNull.Value;
            }
            else
            {
                dbParameter.Value = DBNull.Value;
            }

            if (!parameters.ContainsKey(key))
            {
                parameters.Add(key, dbParameter);
            }
        }

        var dbParameters = parameters.OrderBy(d =>
            d.Key).Select(d => d.Value).ToArray();
        var enumerable = dbParameters.GroupBy(p =>
            p.ParameterName).Select(g => g.First()).ToArray();
        foreach (var p in enumerable)
        {
            dbCommand.Parameters.Add(p);
        }

        dbCommand.CommandText = ReplacePlaceholders(commandText ?? string.Empty);

        dbCommand.CommandText = RestoreEscapedParameterPatterns(dbCommand.CommandText);
        if (dbCommand.CommandType == CommandType.StoredProcedure)
        {
            commandText = dbCommand.CommandText.Replace("\r\n", " ").Replace("\n", " ").Replace("\t",
                " ").Trim();
            var outputParametersNames = dbCommand.Parameters.Cast<DbParameter>().Where(p =>
                p.Direction != ParameterDirection.Input).Select(p => p.ParameterName).ToArray();
            commandText = CleanParamatersBeforeProcedureName(commandText, outputParametersNames);
            commandText = RemoveParameterList(commandText);
            dbCommand.CommandText = commandText;
        }

        // Oracle binds by position unless told otherwise, which a placeholder out of order or used
        // twice would turn into a silently wrong value. A procedure keeps positional binding unless
        // every parameter was named, because generated names mean nothing to the procedure.
        if (ParameterPrefix == ":" && (dbCommand.CommandType == CommandType.Text || allNamed))
        {
            dbCommand.GetType().GetProperty("BindByName", typeof(bool))?.SetValue(dbCommand, true, null);
        }

        return dbCommand.CommandText;
    }

    public (string CommandText, DynamicParameters Parameters, string[] OutputParameterNames,
        string[] ParameterNames)
        PrepareDynamicParameters(IDapperContext context, string? commandText, params object?[] values)
    {
        return PrepareDynamicParameters(context, CommandType.Text, commandText, values);
    }

    public (string CommandText, DynamicParameters Parameters, string[] OutputParameterNames,
        string[] ParameterNames)
        PrepareDynamicParameters(IDapperContext context, CommandType commandType, string? commandText,
            params object?[] values)
    {
        if (string.IsNullOrEmpty(commandText))
        {
            return (string.Empty, new DynamicParameters(), new string[0], new string[0]);
        }

        commandText = EscapeParameterPatterns(commandText);
        commandText = RepalaceAnonymousParameters(commandText);

        var regex = new Regex(RegExValue, RegexOptions.IgnoreCase);
        var matches = regex.Matches(commandText);
        var parameters = new DynamicParameters();
        var outputParameterNames = new List<string>();

        var dictionary = new Dictionary<int, string>();
        var positionalIndexes = new HashSet<int>();
        var occurrence = 0;
        foreach (Match match in matches)
        {
            var index = int.Parse(match.Groups[1].Value);

            // Optional [parameterName]; a positional provider gets one parameter per occurrence.
            var customName = IsPositional
                ? PositionalName(index, occurrence++, positionalIndexes)
                : match.Groups[2].Success ? match.Groups[2].Value : $"{ParameterName}{index}";

            var directionText = match.Groups[3].Success ? match.Groups[3].Value : "in";
            var dbTypeText = match.Groups[4].Success ? match.Groups[4].Value : null;
            var sizeText = match.Groups[5].Success ? match.Groups[5].Value : null;
            var scaleText = match.Groups[6].Success ? match.Groups[6].Value : null;

            var direction = GetParameterDirection(directionText);
            var paramName = IsPositional ? customName : $"{ParameterPrefix}{customName}";
            if (!dictionary.ContainsKey(index))
            {
                dictionary.Add(index, paramName);
            }

            if (direction == ParameterDirection.Output ||
                direction == ParameterDirection.InputOutput ||
                direction == ParameterDirection.ReturnValue)
            {
                outputParameterNames.Add(paramName);
            }

            if (!parameters.ParameterNames.Contains(paramName))
            {
                var dbParameter = ((DapperContext)context).Factory.ClientFactory.CreateParameter()!;
                dbParameter.ParameterName = paramName;
                dbParameter.Direction = direction;

                var dbType = ParseDbType(dbTypeText);
                if (dbType.HasValue)
                {
                    dbParameter.DbType = dbType.Value;
                }

                if (!string.IsNullOrEmpty(sizeText) && string.IsNullOrEmpty(scaleText))
                {
                    if (int.TryParse(sizeText, out var size))
                    {
                        dbParameter.Size = size;
                    }
                }
                else if (!string.IsNullOrEmpty(sizeText) && !string.IsNullOrEmpty(scaleText))
                {
                    if (dbParameter is IDbDataParameter dataParam &&
                        byte.TryParse(sizeText, out var precision) &&
                        byte.TryParse(scaleText, out var scale))
                    {
                        dataParam.Precision = precision;
                        dataParam.Scale = scale;
                    }
                }

                if (direction != ParameterDirection.Output && index < values.Length)
                {
                    dbParameter.Value = values[index] ?? DBNull.Value;
                }
                else
                {
                    dbParameter.Value = DBNull.Value;
                }

                parameters.Add(paramName, dbParameter.Value, dbParameter.DbType, dbParameter.Direction,
                    dbParameter.Size);
            }
        }

        var formattedCommandText = ReplacePlaceholders(commandText ?? string.Empty);

        formattedCommandText = RestoreEscapedParameterPatterns(formattedCommandText);
        if (commandType == CommandType.StoredProcedure)
        {
            formattedCommandText = CleanParamatersBeforeProcedureName(formattedCommandText,
                outputParameterNames);
            formattedCommandText = RemoveParameterList(formattedCommandText);
        }

        return (formattedCommandText, parameters, outputParameterNames.ToArray(),
            dictionary.OrderBy(d => d.Key).Select(c =>
                c.Value).ToArray());
    }

    public static string RepalaceAnonymousParameters(string commandText)
    {
        var literalIndex = 0;
        var literals = new List<string>();

        commandText = Regex.Replace(commandText, @"\\\{\?\}", m =>
        {
            var placeholder = "<<ANONYMOUSLITERAL_" + literalIndex++ + ">>";
            literals.Add("{?}");
            return placeholder;
        });

        var i = 0;
        commandText = Regex.Replace(commandText, @"(?<!\\)\{\?\}", m => "{" + i++ + "}");

        for (var j = 0; j < literalIndex; j++)
        {
            commandText = commandText.Replace("<<ANONYMOUSLITERAL_" + j + ">>", literals[j]);
        }

        return commandText;
    }

    private string CleanParamatersBeforeProcedureName(string commandText,
        IEnumerable<string> outputParametersNames)
    {
        foreach (var name in outputParametersNames)
        {
            var pName = name.TrimStart(ParameterPrefix);
            string? value;
            while ((value = StartsWith(commandText, pName)) != null)
            {
                commandText = commandText.Substring(value.Length).TrimStart().TrimStart('=').TrimStart();
            }

            while ((value = StartsWith(commandText, $"{ParameterPrefix}{pName}")) != null)
            {
                commandText = commandText.Substring(value.Length).TrimStart().TrimStart('=').TrimStart();
            }
        }

        return commandText;
    }

    /// <summary>
    /// Keeps the procedure name only. A procedure called without parameters has no list to remove.
    /// </summary>
    private string RemoveParameterList(string commandText)
    {
        if (IsPositional)
        {
            // "{2:ret} = Proc ..." leaves a nameless "? =" in front of the procedure name.
            commandText = Regex.Replace(commandText, @"^\s*\?\s*=\s*", string.Empty);
        }

        var index = commandText.IndexOf(ParameterPrefix, StringComparison.InvariantCultureIgnoreCase);
        return (index < 0 ? commandText : commandText.Substring(0, index)).Trim();
    }

    private string ReplacePlaceholders(string commandText)
    {
        return Regex.Replace(commandText, RegExValue, m =>
        {
            if (IsPositional)
            {
                return ParameterPrefix;
            }

            var name = m.Groups[2].Success ? m.Groups[2].Value : $"{ParameterName}{m.Groups[1].Value}";
            return $"{ParameterPrefix}{name}";
        }, RegexOptions.IgnoreCase);
    }

    /// <summary>
    /// The name of a positional parameter: <c>Par1</c> for the first use of <c>{1}</c>, and
    /// <c>Par1_3</c> for a later one, so the value index can still be read back from the name.
    /// </summary>
    private string PositionalName(int index, int occurrence, HashSet<int> seen)
    {
        return seen.Add(index) ? $"{ParameterName}{index}" : $"{ParameterName}{index}_{occurrence}";
    }

    /// <summary>The value index a positional parameter name stands for, or -1.</summary>
    internal int PositionalIndex(string parameterName)
    {
        var match = Regex.Match(parameterName, "^" + Regex.Escape(ParameterName) + @"(\d+)(?:_\d+)?$");
        return match.Success ? int.Parse(match.Groups[1].Value) : -1;
    }

    private static string EscapeParameterPatterns(string commandText)
    {
        commandText = Regex.Replace(
            commandText,
            @"\\(" + RegExValue + ")",
            m =>
            {
                var placeholder = "<<LITERAL_" + m.Groups[1].Value.TrimStart('{').TrimEnd('}') + ">>";
                return placeholder;
            });

        return commandText;
    }

    private static ParameterDirection GetParameterDirection(string directionText)
    {
        directionText = directionText.ToLowerInvariant();
        return directionText switch
        {
            "out" or "output" => ParameterDirection.Output,
            "inout" or "input-output" => ParameterDirection.InputOutput,
            "ret" or "return" or "return-value" => ParameterDirection.ReturnValue,
            _ => ParameterDirection.Input
        };
    }

    private static DbType? ParseDbType(string? typeName)
    {
        if (typeName.IsNullOrWhiteSpace())
        {
            return null;
        }

        return typeof(DbType).TryParse(typeName, out var dbType) ? (DbType?)dbType : null;
    }

    private static string RestoreEscapedParameterPatterns(string commandText)
    {
        // Matches: <<LITERAL_   +   RegExCore   +   >>
        var pattern = $@"<<LITERAL_{RegExCore}>>";

        return Regex.Replace(commandText, pattern, match =>
        {
            // Remove the wrapper and restore braces:
            // "<<LITERAL_" prefix is 10 characters (including the underscore)
            var inner = match.Value.Substring("<<LITERAL_".Length);

            // remove the trailing ">>"
            inner = inner.Substring(0, inner.Length - 2);

            // Return the restored literal: { ... }
            return "{" + inner + "}";
        });
    }

    private string? StartsWith(string commandText, string value)
    {
        return commandText.StartsWith(value) ? value : null;
    }
}