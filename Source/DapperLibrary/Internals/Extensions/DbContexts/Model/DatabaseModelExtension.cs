#pragma warning disable CS8620

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.Model;

internal static class DatabaseModelExtension
{
    public static string MakeList(this IDatabaseModel databaseModel, DataColumn[] columns, int maxColumnLength,
        Func<string, int, string>? makeSafe = null)
    {
        if (columns == null || columns.Length < 1)
        {
            throw new ArgumentException(@"Invalid column list!", nameof(columns));
        }

        var stringBuilder = new StringBuilder();
        var isFirst = true;
        var dataColumnArray = columns;
        foreach (var dataColumn in dataColumnArray)
        {
            if (!isFirst)
            {
                stringBuilder.Append(", ");
            }

            stringBuilder.Append((makeSafe ?? ((inputValue, length) => 
                databaseModel.MakeSafe(inputValue, length, true)))(
                dataColumn.ColumnName, maxColumnLength));
            isFirst = false;
        }

        return stringBuilder.ToString();
    }

    extension(IDatabaseModel databaseModel)
    {
        public string MakeList(DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return databaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out _, 
                getTypeFor, makeSafe);
        }

        public string MakeList(DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, out string[] columnDefinitions,
            Func<DataColumn, string>? getTypeFor = null, Func<string, int, string>? makeSafe = null)
        {
            if (columns == null || columns.Count < 1)
            {
                throw new ArgumentException(@"Invalid column list!", nameof(columns));
            }

            var definitions = new List<string>();
            var stringBuilder = new StringBuilder();
            var isFirst = true;
            foreach (DataColumn column in columns)
            {
                if (!isFirst)
                {
                    stringBuilder.Append(", ");
                }

                var str = (makeSafe ?? ((inputValue, length) => 
                    databaseModel.MakeSafe(inputValue, length, true)))(
                        column.ColumnName, maxColumnLength);
                var typeFor = (getTypeFor ?? (c => 
                    c.GetTypeFor(mappedColumnType.Invoke(c.ColumnName), textType))).Invoke(column);
                var format = $"{str} {typeFor}";
                definitions.Add(format);
                stringBuilder.Append(format);
                isFirst = false;
            }

            columnDefinitions = definitions.ToArray();
            return stringBuilder.ToString();
        }

        public string GetCreateTableSql(DataTable? table, int primaryKeySize, int digits = 14, 
            int decimals = 2)
        {
            var sql = new StringBuilder();
            var alterSql = new StringBuilder();

            sql.Append($"CREATE TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} (");

            string GetColumnSize(int index)
            {
                return table.PrimaryKey.Select(c => c.ColumnName).Contains(
                    table.Columns[index].ColumnName)
                    ? primaryKeySize.ToString()
                    : databaseModel.Max;
            }

            for (var i = 0; i < (table?.Columns.Count??0); i++)
            {
                var isNumeric = false;
                var usesColumnDefault = true;

                sql.Append($"\n\t{databaseModel.EncloseInIdentifiers(table?.Columns[i].ColumnName)}");

                switch (table?.Columns[i].DataType.ToString().ToUpper())
                {
                    case "SYSTEM.BOOLEAN":
                        sql.Append($" {databaseModel.Types.Bool}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.INT16":
                        sql.Append($" {databaseModel.Types.Int16}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.INT32":
                        sql.Append($" {databaseModel.Types.Int32}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.INT64":
                        sql.Append($" {databaseModel.Types.Int64}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.DATETIME":
                        sql.Append($" {databaseModel.Types.DateTime}");
                        usesColumnDefault = false;
                        break;
                    case "SYSTEM.BYTE":
                        sql.Append($" {databaseModel.Types.Byte}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.STRING":
                        if (string.IsNullOrEmpty(GetColumnSize(i)))
                        {
                            sql.AppendFormat($" {databaseModel.Types.Text}");
                        }
                        else
                        {
                            sql.AppendFormat($" {databaseModel.Types.VarChar}", 
                                table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == 
                                    int.MaxValue
                                ? GetColumnSize(i)
                                : table.Columns[i].MaxLength.ToString());
                        }
                        break;
                    case "SYSTEM.BYTE[]":
                        if (string.IsNullOrEmpty(GetColumnSize(i)))
                        {
                            sql.AppendFormat($" {databaseModel.Types.VarBinary}[4000]");
                        }
                        else
                        {
                            sql.AppendFormat($" {databaseModel.Types.VarBinary}",
                                table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == 
                                    int.MaxValue
                                    ? GetColumnSize(i)
                                    : table.Columns[i].MaxLength.ToString());
                        }
                        break;
                    case "SYSTEM.CHAR":
                        if (string.IsNullOrEmpty(GetColumnSize(i)))
                        {
                            sql.AppendFormat($" {databaseModel.Types.Char}[4000]");
                        }
                        else
                        {
                            sql.AppendFormat($" {databaseModel.Types.VarBinary}",
                                table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                                    ? GetColumnSize(i)
                                    : "4000");
                        }
                        break;
                    case "SYSTEM.SINGLE":
                        sql.Append(databaseModel.Types.Single);
                        isNumeric = true;
                        break;
                    case "SYSTEM.DOUBLE":
                        sql.Append($" {databaseModel.Types.Double}");
                        isNumeric = true;
                        break;
                    case "SYSTEM.DECIMAL":
                        sql.AppendFormat($" {databaseModel.Types.Decimal}({digits}, {decimals})");
                        isNumeric = true;
                        break;
                    default:
                        sql.AppendFormat($" {databaseModel.Types.VarChar}", table?.Columns[i].MaxLength??100);
                        break;
                }

                if (table?.Columns[i].AutoIncrement??false)
                {
                    sql.AppendFormat(" IDENTITY({0},{1})",
                        table.Columns[i].AutoIncrementSeed,
                        table.Columns[i].AutoIncrementStep);
                }
                else
                {
                    AddDefaultConstraint(databaseModel, table, i, usesColumnDefault, isNumeric, alterSql);
                }

                if (!table?.Columns[i].AllowDBNull??false)
                {
                    sql.Append(" NOT NULL");
                }

                sql.Append(",");
            }

            AddPrimaryKeyConstraint(databaseModel, table, sql);

            sql.AppendFormat("\n);\n{0}", alterSql);

            return sql.ToString();
        }
    }

    private static void AddDefault(IDatabaseModel databaseModel, DataTable? table, int i, 
        StringBuilder alterSql)
    {
        try
        {
            var xml = new XmlDocument();

            if (table != null)
            {
                xml.LoadXml(table.Columns[i].Caption);

                var replaceNonAlphaNumeric = table.Columns[i].ColumnName.ReplaceNonAlphaNumeric();
                var encloseInIdentifiers = databaseModel.EncloseInIdentifiers(
                    table.Columns[i].ColumnName);
                var innerText = xml.GetElementsByTagName("defaultValue")[0]?.InnerText ?? "NULL";
                alterSql.Append(
                    $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table.TableName)} ADD CONSTRAINT " +
                    $"[DF_{table.TableName.ReplaceNonAlphaNumeric()}_{replaceNonAlphaNumeric}]  DEFAULT " +
                    $"({innerText}) FOR {encloseInIdentifiers};");
            }
        }
        catch (Exception ex)
        {
            if (databaseModel.Logger != null)
            {
                databaseModel.Logger.LogError(ex, ex.Message);
            }
            else
            {
                throw;
            }
        }
    }

    private static void AddDefaultConstraint(IDatabaseModel databaseModel, DataTable? table, int i, 
        bool usesColumnDefault, bool isNumeric, StringBuilder alterSql)
    {
        if (table?.Columns[i].DefaultValue != DBNull.Value)
        {
            if (usesColumnDefault)
            {
                var replaceNonAlphaNumeric = table?.Columns[i].ColumnName.ReplaceNonAlphaNumeric();
                var encloseInIdentifiers = databaseModel.EncloseInIdentifiers(table?.Columns[i].ColumnName);
                if (isNumeric)
                {
                    alterSql.Append(
                        $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} ADD CONSTRAINT " +
                        $"[DF_{table?.TableName.ReplaceNonAlphaNumeric()}_{replaceNonAlphaNumeric}] " +
                        $"DEFAULT ({table?.Columns[i].DefaultValue}) FOR {encloseInIdentifiers};");
                }
                else
                {
                    alterSql.Append(
                        $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} ADD CONSTRAINT " +
                        $"[DF_{table?.TableName.ReplaceNonAlphaNumeric()}_{replaceNonAlphaNumeric}] " +
                        $"DEFAULT ('{table?.Columns[i].DefaultValue}') FOR {encloseInIdentifiers};");
                }
            }
            else
            {
                AddDefault(databaseModel, table, i, alterSql);
            }
        }
    }

    private static void AddPrimaryKeyConstraint(IDatabaseModel databaseModel, DataTable? table, 
        StringBuilder sql)
    {
        if (table?.PrimaryKey.Length > 0)
        {
            var primaryKeySql = new StringBuilder();

            primaryKeySql.Append($"\n\tCONSTRAINT PK_{table.TableName.ReplaceNonAlphaNumeric()} PRIMARY KEY (");

            foreach (var column in table.PrimaryKey)
            {
                primaryKeySql.Append($"{databaseModel.EncloseInIdentifiers(column.ColumnName)},");
            }

            primaryKeySql.Remove(primaryKeySql.Length - 1, 1);
            primaryKeySql.Append(")");

            sql.Append(primaryKeySql);
        }
        else
        {
            sql.Remove(sql.Length - 1, 1);
        }
    }

    extension(IDatabaseModel databaseModel)
    {
        public string DumpRow(DataRow dataRow, object[]? itemArray = null)
        {
            if (itemArray == null)
            {
                itemArray = dataRow.ItemArray;
            }
            var names = dataRow.Table.Columns.Cast<DataColumn>().Select(c => 
                c.ColumnName).ToArray();
            var namesLength = names.Length;
            return string.Join(", ", System.Linq.Enumerable.Range(0, namesLength).Select(i =>
            {
                var name = names[i];
                return $"{databaseModel.EncloseInIdentifiers(name)}: {itemArray[i]}";
            }).ToArray());
        }

        public void DumpRowsInState(DataTable? dataTable, DataRowState dataRowState)
        {
            foreach (var dataRow in dataTable?.GetRowsInState(dataRowState) ?? [])
            {
                var dumpRow = databaseModel.DumpRow(dataRow, dataRow.ItemArray);
                databaseModel.Logger?.LogInformation($"Row {dataRowState} => {dumpRow}");
            }
        }

        public string EncloseInIdentifiers(string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException(@"An identifier name is required.", nameof(name));
            }

            var beginDelimiter = databaseModel.BeginDelimiter ?? string.Empty;
            var endDelimiter = databaseModel.EndDelimiter ?? string.Empty;

            if (beginDelimiter.Length == 0 || endDelimiter.Length == 0)
            {
                // No provider ships without delimiters, but a hand-rolled IDatabaseModel can.
                // Without delimiters the name cannot be quoted, so only accept names that
                // cannot break out of the statement they are interpolated into.
                if (!SafeUndelimitedIdentifier.IsMatch(name!))
                {
                    throw new ArgumentException(
                        @"The database model defines no identifier delimiters, so only simple identifiers are accepted.",
                        nameof(name));
                }

                return name!;
            }

            // An already correctly delimited name (including multi-part names such as
            // [dbo].[Orders]) is passed through unchanged.
            if (IsFullyDelimited(name!, beginDelimiter, endDelimiter))
            {
                return name!;
            }

            // Anything else is treated as a single raw identifier. The closing delimiter is
            // doubled so that a name such as "Orders] ; DROP TABLE Audit --" stays one
            // identifier instead of terminating the quoted name and injecting a statement.
            var escaped = name!.Replace(endDelimiter, endDelimiter + endDelimiter);
            return $"{beginDelimiter}{escaped}{endDelimiter}";
        }

        public string MakeSafe(string? inputValue, int maxColumnLength,
            bool firstLetterUppercase)
        {
            var name = inputValue?.Trim();

            name = (firstLetterUppercase ? name?.EnsureFirstLetterUpper() : name) ?? string.Empty;
            return databaseModel.EncloseInIdentifiers(name.Substring(0, 
                Math.Min(maxColumnLength, name.Length)));
        }

        public string RemoveIdentifiers(string? value)
        {
            return value.TrimStart(databaseModel.BeginDelimiter).TrimEnd(databaseModel.EndDelimiter);
        }
    }

    private static readonly Regex SafeUndelimitedIdentifier = new(@"^[\p{L}_][\p{L}\p{Nd}_$#@]*$");

    private static readonly Dictionary<string, Regex> FullyDelimitedPatterns = new();

    /// <summary>
    /// True when <paramref name="name" /> is already a well formed delimited identifier, i.e. one
    /// or more dot separated parts that are each wrapped in the provider delimiters and contain no
    /// unescaped closing delimiter. <c>[dbo].[Orders]</c> qualifies; <c>[Orders]; DROP TABLE x--</c>
    /// does not, and is therefore re-escaped by the caller.
    /// </summary>
    private static bool IsFullyDelimited(string name, string beginDelimiter, string endDelimiter)
    {
        // Every shipped provider uses a single character delimiter ([ ], " ", ` `). For anything
        // longer the character class below cannot be built safely, so fall back to escaping the
        // name unconditionally - the safe direction.
        if (endDelimiter.Length != 1)
        {
            return false;
        }

        var cacheKey = $"{beginDelimiter} {endDelimiter}";
        Regex? regex;
        lock (FullyDelimitedPatterns)
        {
            if (!FullyDelimitedPatterns.TryGetValue(cacheKey, out regex))
            {
                var begin = Regex.Escape(beginDelimiter);
                var end = Regex.Escape(endDelimiter);
                // A part is: begin, any run of characters that does not contain the closing
                // delimiter, end. Doubled closing delimiters are accepted as escaped content.
                // Regex.Escape does not escape ']', so a naive "[^]]" would be a malformed class.
                // Spelling the delimiter as a \uXXXX escape keeps the class valid for every one.
                var endCodePoint = @"\u" + ((int)endDelimiter[0]).ToString("x4", CultureInfo.InvariantCulture);
                var part = $"{begin}(?:[^{endCodePoint}]|{end}{end})*{end}";
                regex = new Regex($"^{part}(?:\\.{part})*$");
                FullyDelimitedPatterns[cacheKey] = regex;
            }
        }

        return regex.IsMatch(name);
    }
}