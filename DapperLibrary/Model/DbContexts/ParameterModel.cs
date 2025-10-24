using Dapper;
using DapperLibrary.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;

namespace DapperLibrary.DbContexts
{
    public class ParameterModel
    {
        // Pattern: {index[:[parameterName]][:direction][,DbType(size|precision,scale)]}
        private const string RegExValue =
            @"\{(\d+)(?:\:\[([\w]+)\])?(?::([\w-]+))?(?:,\s*([\w]+)(?:\((\d+)(?:\s*,\s*(\d+))?\))?)?\}";

        private Func<IDatabaseModel, IDbCommand, string, object?[], string>? _prepareCommandParameters;

        internal ParameterModel() { }

        public string ParameterPrefix { get; set; } = "@";
        public string ParameterName { get; set; } = "Par";
        public bool AddIndex { get; set; } = true;

        public Func<IDatabaseModel, IDbCommand, string, object?[], string> PrepareCommandParameters
        {
            get => _prepareCommandParameters ??= DefaultPrepareCommandParameters;
            set => _prepareCommandParameters = value;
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
                return null;

            return typeof(DbType).TryParse(typeName, out var dbType) ? (DbType)dbType : null;
        }

        public string DefaultPrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand, string commandText, object?[] values)
        {
            var matches = Regex.Matches(commandText, RegExValue, RegexOptions.IgnoreCase);
            var parameters = new Dictionary<int, DbParameter>();

            foreach (Match match in matches)
            {
                var index = int.Parse(match.Groups[1].Value);

                // Optional [parameterName]
                var customName = match.Groups[2].Success ? match.Groups[2].Value : $"{ParameterName}{index}";

                var directionText = match.Groups[3].Success ? match.Groups[3].Value : "in";
                var dbTypeText = match.Groups[4].Success ? match.Groups[4].Value : null;
                var sizeText = match.Groups[5].Success ? match.Groups[5].Value : null;
                var scaleText = match.Groups[6].Success ? match.Groups[6].Value : null;

                var dbParameter = (DbParameter)dbCommand.CreateParameter();
                dbParameter.ParameterName = $"{ParameterPrefix}{customName}";
                dbParameter.Direction = GetParameterDirection(directionText);

                var dbType = ParseDbType(dbTypeText);
                if (dbType.HasValue)
                    dbParameter.DbType = dbType.Value;

                if (!string.IsNullOrEmpty(sizeText) && string.IsNullOrEmpty(scaleText))
                {
                    if (int.TryParse(sizeText, out var size))
                        dbParameter.Size = size;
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

                if (dbParameter.Direction != ParameterDirection.Output && index < values.Length)
                {
                    dbParameter.Value = values[index] ?? DBNull.Value;
                }
                else
                {
                    dbParameter.Value = DBNull.Value;
                }
                if (!parameters.ContainsKey(index))
                {
                    parameters.Add(index, dbParameter);
                }
            }

            var dbParameters = parameters.OrderBy(d => d.Key).Select(d => d.Value).ToArray();
            var enumerable = dbParameters.GroupBy(p => p.ParameterName).Select(g => g.First()).ToArray();
            foreach (var p in enumerable)
                dbCommand.Parameters.Add(p);

            dbCommand.CommandText = Regex.Replace(
                commandText,
                RegExValue,
                m => $"{ParameterPrefix}{(m.Groups[2].Success ? m.Groups[2].Value : $"{ParameterName}{m.Groups[1].Value}")}"
            );

            if (dbCommand.CommandType == CommandType.StoredProcedure)
            {
                commandText = dbCommand.CommandText.Replace("\r\n", " ").Replace("\n", " ").Replace("\t", " ").Trim();
                var outputParametersNames = dbCommand.Parameters.Cast<DbParameter>().Where(p => p.Direction != ParameterDirection.Input).Select(p => p.ParameterName).ToArray();
                commandText = CleanParamatersBeforeProcedureName(commandText, outputParametersNames);
                commandText = commandText.Substring(0, commandText.IndexOf(databaseModel.ParameterPrefix, StringComparison.InvariantCultureIgnoreCase)).Trim();
                dbCommand.CommandText = commandText;

            }
            return dbCommand.CommandText;
        }

        private string CleanParamatersBeforeProcedureName(string commandText, IEnumerable<string> outputParametersNames)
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

        private string? StartsWith(string commandText, string value)
        {
            return commandText.StartsWith(value) ? value : null;
        }

        public (string CommandText, DynamicParameters Parameters, string[] OutputParameterNames, string[] ParameterNames)
            PrepareDynamicParameters(IDapperContext context, string? commandText, params object?[] values)
        {
            return PrepareDynamicParameters(context, CommandType.Text, commandText, values);
        }

        public (string CommandText, DynamicParameters Parameters, string[] OutputParameterNames, string[] ParameterNames)
            PrepareDynamicParameters(IDapperContext context, CommandType commandType, string? commandText, params object?[] values)
        {
            if (string.IsNullOrEmpty(commandText))
                return (string.Empty, new DynamicParameters(), new string[0], new string[0]);

            var regex = new Regex(RegExValue, RegexOptions.IgnoreCase);
            var matches = regex.Matches(commandText!);
            var parameters = new DynamicParameters();
            var outputParameterNames = new List<string>();

            var dictionary = new Dictionary<int, string>();
            foreach (Match match in matches)
            {
                var index = int.Parse(match.Groups[1].Value);

                // Optional [parameterName]
                var customName = match.Groups[2].Success ? match.Groups[2].Value : $"{ParameterName}{index}";

                var directionText = match.Groups[3].Success ? match.Groups[3].Value : "in";
                var dbTypeText = match.Groups[4].Success ? match.Groups[4].Value : null;
                var sizeText = match.Groups[5].Success ? match.Groups[5].Value : null;
                var scaleText = match.Groups[6].Success ? match.Groups[6].Value : null;

                var direction = GetParameterDirection(directionText);
                var paramName = $"{ParameterPrefix}{customName}";
                dictionary.Add(index, paramName);
                if (direction == ParameterDirection.Output ||
                    direction == ParameterDirection.InputOutput ||
                    direction == ParameterDirection.ReturnValue)
                {
                    outputParameterNames.Add(paramName);
                }

                if (!parameters.ParameterNames.Contains(paramName))
                {
                    var dbParameter = context.Factory.ClientFactory.CreateParameter();
                    dbParameter!.ParameterName = paramName;
                    dbParameter.Direction = direction;

                    var dbType = ParseDbType(dbTypeText);
                    if (dbType.HasValue)
                        dbParameter.DbType = dbType.Value;

                    if (!string.IsNullOrEmpty(sizeText) && string.IsNullOrEmpty(scaleText))
                    {
                        if (int.TryParse(sizeText, out var size))
                            dbParameter.Size = size;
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
                        dbParameter.Value = values[index] ?? DBNull.Value;
                    else
                        dbParameter.Value = DBNull.Value;

                    parameters.Add(paramName, dbParameter.Value, dbParameter.DbType, dbParameter.Direction, dbParameter.Size);
                }
            }

            var formattedCommandText = regex.Replace(commandText ?? string.Empty,
                m => $"{ParameterPrefix}{(m.Groups[2].Success ? m.Groups[2].Value : $"{ParameterName}{m.Groups[1].Value}")}");

            if (commandType == CommandType.StoredProcedure)
            {
                formattedCommandText = CleanParamatersBeforeProcedureName(formattedCommandText, outputParameterNames);
                formattedCommandText = formattedCommandText
                    .Substring(0, formattedCommandText.IndexOf(context.DatabaseModel.ParameterPrefix, StringComparison.InvariantCultureIgnoreCase)).Trim();
            }

            return (formattedCommandText, parameters, outputParameterNames.ToArray(), dictionary.OrderBy(d => d.Key).Select(c => c.Value).ToArray());
        }
    }
}
