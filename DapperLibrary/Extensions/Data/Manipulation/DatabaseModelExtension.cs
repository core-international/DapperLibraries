using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Data.Manipulation;

public static class DatabaseModelExtension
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

            stringBuilder.Append((makeSafe ?? ((inputValue, length) => databaseModel.MakeSafe(inputValue, length, true)))(dataColumn.ColumnName, maxColumnLength));
            isFirst = false;
        }

        return stringBuilder.ToString();
    }

    public static string MakeList(this IDatabaseModel databaseModel, DataColumnCollection columns,
        Func<string, string> mappedColumnType,
        int maxColumnLength, string textType, Func<DataColumn, string>? getTypeFor = null,
        Func<string, int, string>? makeSafe = null)
    {
        return databaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out _, getTypeFor, makeSafe);
    }

    public static string MakeList(this IDatabaseModel databaseModel, DataColumnCollection columns,
        Func<string, string> mappedColumnType,
        int maxColumnLength, string textType, out string[] columnDefinitions,
        Func<DataColumn, string>? getTypeFor = null,
        Func<string, int, string>? makeSafe = null)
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

            var str = (makeSafe ?? ((inputValue, length) => databaseModel.MakeSafe(inputValue, length, true)))(column.ColumnName, maxColumnLength);
            var typeFor = (getTypeFor ?? (c => c.GetTypeFor(mappedColumnType.Invoke(c.ColumnName), textType))).Invoke(column);
            var format = $"{str} {typeFor}";
            definitions.Add(format);
            stringBuilder.Append(format);
            isFirst = false;
        }

        columnDefinitions = definitions.ToArray();
        return stringBuilder.ToString();
    }

    public static string GetCreateTableSql(this IDatabaseModel databaseModel, DataTable? table, int primaryKeySize, int digits = 14, int decimals = 2,
        ILogger? logger = null)
    {
        var sql = new StringBuilder();
        var alterSql = new StringBuilder();

        sql.Append($"CREATE TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} (");

        string GetColumnSize(int index)
        {
            return table.PrimaryKey.Select(c => c.ColumnName).Contains(table.Columns[index].ColumnName)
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
                    sql.Append($" {databaseModel.BitType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT16":
                    sql.Append($" {databaseModel.SmallIntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT32":
                    sql.Append($" {databaseModel.IntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT64":
                    sql.Append($" {databaseModel.BigIntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.DATETIME":
                    sql.Append($" {databaseModel.DateTimeType}");
                    usesColumnDefault = false;
                    break;
                case "SYSTEM.BYTE":
                    sql.Append($" {databaseModel.TinyInt}");
                    isNumeric = true;
                    break;
                case "SYSTEM.STRING":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {databaseModel.TextType}");
                    }
                    else
                    {
                        sql.AppendFormat($" {databaseModel.VarCharType}", table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                            ? GetColumnSize(i)
                            : table.Columns[i].MaxLength.ToString());
                    }
                    break;
                case "SYSTEM.BYTE[]":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {databaseModel.VarBinary}[4000]");
                    }
                    else
                    {
                        sql.AppendFormat($" {databaseModel.VarBinary}",
                            table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                                ? GetColumnSize(i)
                                : table.Columns[i].MaxLength.ToString());
                    }
                    break;
                case "SYSTEM.CHAR":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {databaseModel.CharType}[4000]");
                    }
                    else
                    {
                        sql.AppendFormat($" {databaseModel.VarBinary}",
                            table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                                ? GetColumnSize(i)
                                : "4000");
                    }
                    break;
                case "SYSTEM.SINGLE":
                    sql.Append(databaseModel.SingleType);
                    isNumeric = true;
                    break;
                case "SYSTEM.DOUBLE":
                    sql.Append($" {databaseModel.DoubleType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.DECIMAL":
                    sql.AppendFormat($" {databaseModel.DecimalType}({digits}, {decimals})");
                    isNumeric = true;
                    break;
                default:
                    sql.AppendFormat($" {databaseModel.VarCharType}", table?.Columns[i].MaxLength??100);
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
                AddDefaultConstraint(databaseModel, table, i, usesColumnDefault, isNumeric, alterSql, logger);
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

    private static void AddDefault(IDatabaseModel databaseModel, DataTable? table, int i, StringBuilder alterSql, ILogger? logger = null)
    {
        try
        {
            var xml = new XmlDocument();

            if (table != null)
            {
                xml.LoadXml(table.Columns[i].Caption);

                alterSql.Append(
                    $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table.TableName)} ADD CONSTRAINT " +
                    $"[DF_{table.TableName.ReplaceNonAlphaNumeric()}_{table.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}]  DEFAULT " +
                    $"({xml.GetElementsByTagName("defaultValue")[0]?.InnerText ?? "NULL"}) FOR {databaseModel.EncloseInIdentifiers(table.Columns[i].ColumnName)};");
            }
        }
        catch (Exception ex)
        {
            if (logger != null)
            {
                logger.LogError(ex, ex.Message);
            }
            else
            {
                throw;
            }
        }
    }

    private static void AddDefaultConstraint(IDatabaseModel databaseModel, DataTable? table, int i, bool usesColumnDefault,
        bool isNumeric, StringBuilder alterSql, ILogger? logger = null)
    {
        if (table?.Columns[i].DefaultValue != DBNull.Value)
        {
            if (usesColumnDefault)
            {
                if (isNumeric)
                {
                    alterSql.Append(
                        $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} ADD CONSTRAINT " +
                        $"[DF_{table?.TableName.ReplaceNonAlphaNumeric()}_{table?.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}] " +
                        $"DEFAULT ({table?.Columns[i].DefaultValue}) FOR {databaseModel.EncloseInIdentifiers(table?.Columns[i].ColumnName)};");
                }
                else
                {
                    alterSql.Append(
                        $"\nALTER TABLE {databaseModel.EncloseInIdentifiers(table?.TableName)} ADD CONSTRAINT " +
                        $"[DF_{table?.TableName.ReplaceNonAlphaNumeric()}_{table?.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}] " +
                        $"DEFAULT ('{table?.Columns[i].DefaultValue}') FOR {databaseModel.EncloseInIdentifiers(table?.Columns[i].ColumnName)};");
                }
            }
            else
            {
                AddDefault(databaseModel, table, i, alterSql, logger);
            }
        }
    }

    private static void AddPrimaryKeyConstraint(IDatabaseModel databaseModel, DataTable? table, StringBuilder sql)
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

    public static string DumpRow(this IDatabaseModel databaseModel, DataRow dataRow, object[]? itemArray = null)
    {
        if (itemArray == null)
        {
            itemArray = dataRow.ItemArray;
        }
        var names = dataRow.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        var namesLength = names.Length;
        return string.Join(", ", Enumerable.Range(0, namesLength).Select(i =>
        {
            var name = names[i];
            return $"{databaseModel.EncloseInIdentifiers(name)}: {itemArray[i]}";
        }).ToArray());
    }

    public static void DumpRowsInState(this IDatabaseModel databaseModel, DataTable? dataTable, ILogger? logger,
        DataRowState dataRowState)
    {
        foreach (var dataRow in dataTable?.GetRowsInState(dataRowState) ?? [])
        {
            logger?.LogInformation($"Row {dataRowState} => {databaseModel.DumpRow(dataRow, dataRow.ItemArray)}");
        }
    }

    public static string EncloseInIdentifiers(this IDatabaseModel databaseModel, string? name)
    {
        if (name != null && !name.StartsWith(databaseModel.BeginDelimiter))
        {
            name = $"{databaseModel.BeginDelimiter}{name}";
        }

        if (name != null && !name.EndsWith(databaseModel.EndDelimiter))
        {
            name = $"{name}{databaseModel.EndDelimiter}";
        }

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException(nameof(name));
        }
        return name ?? string.Empty;
    }

    public static string MakeSafe(this IDatabaseModel databaseModel, string? inputValue, int maxColumnLength,
        bool firstLetterUppercase)
    {
        var name = inputValue?.Trim();

        name = (firstLetterUppercase ? name?.EnsureFirstLetterUpper() : name) ?? string.Empty;
        return databaseModel.EncloseInIdentifiers(name.Substring(0, Math.Min(maxColumnLength, name.Length)));
    }

    public static string RemoveIdentifiers(this IDatabaseModel databaseModel, string? value)
    {
        return value.TrimStart(databaseModel.BeginDelimiter).TrimEnd(databaseModel.EndDelimiter);
    }
}