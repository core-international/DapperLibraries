#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
using DataRow = ms::System.Data.DataRow;
using DataColumn = ms::System.Data.DataColumn;
using DbType = ms::System.Data.DbType;
using DbParameter = ms::System.Data.Common.DbParameter;
using SqlCommand = ms::System.Data.SqlClient.SqlCommand;
#else
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
#endif
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CoreLibrary.Utility.Conversion;
using DapperLibrary.Base;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.Helpers;
using DapperLibrary.Data.Mapping;
using DapperLibrary.DataAccess;
using DapperLibrary.DbContexts;

#if NETSTANDARD
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
#else
#endif

namespace DapperLibrary.Extensions;

internal static class DapperContextExtension
{
    public static string PrepareCommandText(this IDapperContext database, string? commandText, int initialOffset, bool useParameters)
    {
        return useParameters
            ? ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset)??String.Empty
            : commandText??String.Empty;
    }

    public static string? ReplaceAnonymousParametersSavingOffset(this IDapperContext database, string? commandText,
        int initialOffset)
    {
        commandText = ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
        return commandText;
    }

    public static string MakePrimaryKeysWhere(this IDapperContext database, string?[]? primaryKeys,
        params DbParameter?[]? parameters)
    {
        if (primaryKeys != null)
        {
            return database.MakePrimaryKeysWhere(primaryKeys, null, parameters, 0, false);
        }
        return String.Empty;
    }

    public static int CreateTableAsSelect(this IDapperContext database, string tableName, ref string? sqlText,
        params object?[] parameters)
    {
        sqlText = CreateTableAsSelectText(database, tableName, sqlText);

        var offset = 0;
        sqlText = ParameterReplacerHelper.ReplaceAnonymousParameters(sqlText, ref offset);
        return database.SetData(sqlText, parameters);
    }

    public static string CreateTableAsSelectText(IDapperContext database, string tableName, string? sqlText)
    {
        sqlText ??= String.Empty;
        if (database.Factory.ProviderType.Namespace == typeof(SqlCommand).Namespace)
        {
            return StandardProviders.GetSqlClientCreateTableAsSelectText(database, tableName, sqlText);
        }

        if (database.Factory.ProviderType.Namespace == StandardProviders.OleDb)
        {
            return StandardProviders.GetOleDbCreateTableAsSelectText(database, tableName, sqlText);
        }

        if (database.Factory.ProviderType.Namespace != StandardProviders.Odbc)
        {
            return StandardProviders.GetOdbcCreateTableAsSelectText(database, tableName, sqlText);
        }

        return database.Factory.CreateTableAsSelect.Invoke(tableName, sqlText) ?? string.Empty;
    }

    public static void CreateTableAsSelect(DapperContext dataBase, DataTable dataTable, int digits = 14, int decimals = 2, string stringSize = "4000")
    {
        var dataColumns = dataTable.Columns.Cast<DataColumn>().ToArray();
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine($"CREATE TABLE {dataBase.EncloseInIdentifiers(dataTable.TableName)} (");
        for (var index = 0; index < dataColumns.Length; index++)
        {
            var dataColumn = dataColumns[index];
            var notNullOrDefault = dataTable.PrimaryKey.Select(c => c.ColumnName).Contains(dataColumn.ColumnName)
                ? "NOT NULL"
                : string.Empty;
            var comma = index < dataColumns.Length - 1 ? "," : string.Empty;
            var dbType = ToDbTypeHelper.ToDbType(dataBase, dataColumn.DataType, out var dateTimeOffsetType)
                ?.ToString();
            if (!string.IsNullOrEmpty(dateTimeOffsetType))
            {
                dbType = dateTimeOffsetType;
            }

            var type = dataColumn.DataType == typeof(string) ? $"({stringSize})" :
                dataColumn.DataType == typeof(decimal) ? $"({digits}, {decimals})" : string.Empty;

            stringBuilder.AppendLine(
                $"{dataBase.EncloseInIdentifiers(dataColumn.ColumnName)} {dbType}{type} {notNullOrDefault}{comma}");
        }

        if (dataTable.PrimaryKey.Length > 0)
        {
            stringBuilder.AppendLine("PRIMARY KEY (");
            for (var index = 0; index < dataTable.PrimaryKey.Length; index++)
            {
                var dataColumn = dataTable.PrimaryKey[index];
                stringBuilder.Append(dataBase.EncloseInIdentifiers(dataColumn.ColumnName));
                if (index < dataTable.PrimaryKey.Length - 1)
                {
                    stringBuilder.Append(", ");
                }
            }

            stringBuilder.AppendLine(")");
        }

        stringBuilder.AppendLine(")");
        dataBase.SetData(stringBuilder.ToString());
    }

    public static string MakePrimaryKeysWhere(this IDapperContext _database, string?[] primaryKeys, Operators[]? operators,
        DbParameter?[]? parameters, int initialOffset, bool useParameterName)
    {
        var whereSql = string.Empty;
        for (var i = 0; i < primaryKeys.Length; i++)
        {
            if (operators == null || operators[i] == Operators.Equal)
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql,
                    $"({_database.EncloseInIdentifiers(primaryKeys[i])} = {GetParameterName(parameters, initialOffset, i, useParameterName)} OR (",
                    _database.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NULL))"
                });
            }
            else if (operators[i] == Operators.NotEqual)
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql,
                    $"({_database.EncloseInIdentifiers(primaryKeys[i])} != {GetParameterName(parameters, initialOffset, i, useParameterName)} OR (",
                    _database.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NOT NULL) OR (",
                    _database.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NOT NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NULL))"
                });
            }
            else
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql, $"({_database.DatabaseModel.BeginDelimiter + primaryKeys[i] + _database.DatabaseModel.EndDelimiter} " +
                              $"{OperatorUtility.ToString(operators[i])} {GetParameterName(parameters, initialOffset, i, useParameterName)})"
                });
            }

            if (i != primaryKeys.Length - 1)
            {
                whereSql = whereSql + " AND ";
            }
        }

        if (whereSql == string.Empty)
        {
            whereSql = "(1=1)";
        }

        return whereSql;
    }

    private static string GetParameterName(DbParameter?[]? parameters, int initialOffset, int i,
        bool useParameterName)
    {
        if (useParameterName)
        {
            return parameters?[i + initialOffset]?.ParameterName??String.Empty;
        }

        return ParameterReplacerHelper.GetAsParameterIndex(i + initialOffset);
    }

    public static void GetPrimaryKeyParameters(this IDapperContext database, int rowIndex,
        string[]? primaryKeys,
        KeyValuePair<string, object>[]? otherFieldValues,
        DataRow[] sourceDataTableRows, out DbParameter?[]? parameters)
    {
        parameters = new DbParameter?[primaryKeys?.Length??0];
        var index = 0;
        for (var i = 0; i < primaryKeys?.Length; i++)
        {
            var found = false;
            if (otherFieldValues != null)
            {
                foreach (var t in otherFieldValues)
                {
                    if (t.Key == primaryKeys[index])
                    {
                        parameters[i] =
                            database.ParameterUtility
                                .GetParameter(primaryKeys[index], default, t.Value);
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                parameters[i] =
                    database.ParameterUtility
                        .GetParameter(
                            primaryKeys[index], default,
                            sourceDataTableRows[rowIndex][primaryKeys[index]]);
                index++;
            }
        }
    }

    public static DataTable? SelectRowByColumnNames(this IDapperContext database, string? tableName,
        Dictionary<string, object> columnNames, string[]? selectList)
    {
        var join = selectList == null ? "*" : string.Join(", ", selectList);
        var sqlSelect = $"SELECT {join} FROM {database.EncloseInIdentifiers(tableName)}";
        var where = string.Join(" AND ",
            columnNames.Keys.Select(p =>
                $"{database.EncloseInIdentifiers(p)}={database.MergeValueAsString(columnNames[p])}")
#if NET35
                    .ToArray()
#endif
        );

        var dataTableFromSelect = database.GetDataTable($"{sqlSelect} WHERE {where}");
        return dataTableFromSelect;
    }

    public static object[]? ArrangeParameters<T>(this IDapperContext database, T[]? parameters, string? tableName,
        out string[]? columnsUsedInWhere) where T : DbParameter
    {
        object[]? values;
        columnsUsedInWhere = null;
        if (string.IsNullOrEmpty(tableName))
        {
            values = parameters != null ? (from p in parameters select p.Value).ToArray() : null;
        }
        else
        {
            var typeArray = database.GetColumnTypes(tableName);
            columnsUsedInWhere = database.GetPrimaryKeyColumnNames(tableName).ToArray();
            var strArray = database.GetColumnNames(tableName).ToArray();

            database.ArrangeParameters(parameters, strArray, typeArray, out var parameterValues);
            values = parameterValues;
        }

        return values;
    }

    public static T[]? ArrangeParameters<T>(this IDapperContext database, T[]? parameters, string[]? fieldNames,
        Type[]? fieldTypes, out object[]? parameterValues) where T : DbParameter?
    {
        if (parameters == null)
        {
            parameterValues = null;
            return null;
        }

        for (var i = 0; i <= parameters.Length - 1; i++)
        {
            if (parameters[i].Value != null && parameters[i].Value.GetType() == typeof(SelectDefinition))
            {
                parameters[i].Value = database.GetScalar<object>(((SelectDefinition)
                    parameters[i].Value).SqlSelect);
            }
            else
            {
                if (fieldNames != null)
                {
                    for (var j = 0; j <= fieldNames.Length - 1; j++)
                    {
                        if (parameters[i].SourceColumn == fieldNames[j] &&
                            (parameters[i].Value == null || Convert.ToString(parameters[i].Value) == string.Empty))
                        {
                            parameters[i].Value = DBNull.Value;
                        }

                        if (parameters[i].SourceColumn == fieldNames[j])
                        {
                            if (fieldTypes != null)
                            {
                                parameters[i].DbType = DbTypeMapper.Instance.ToDbType(fieldTypes[j]);
                            }

                            var value = parameters[i].Value;
                            if (value != null && value is string && parameters[i].DbType != DbType.AnsiString &&
                                parameters[i].DbType !=
                                DbType.AnsiStringFixedLength && parameters[i].DbType !=
                                DbType.StringFixedLength && parameters[i].DbType != DbType.String &&
                                string.IsNullOrEmpty(DbConvert.Instance.ToString(value)))
                            {
                                parameters[i].Value = DBNull.Value;
                            }

                            if (parameters[i].Value != DBNull.Value)
                            {
                                parameters[i].Value = ArrangeParameterValue(parameters[i].DbType,
                                    parameters[i].Value);
                            }
                            else
                            {
                                parameters[i].Value = DBNull.Value;
                            }

                            break;
                        }
                    }
                }
            }
        }

        parameterValues = parameters.Select(p => p.Value).ToArray();

        return parameters;
    }

    public static object ArrangeParameterValue(DbType parametersDbType, object parametersValue)
    {
        switch (parametersDbType)
        {
            case DbType.Byte:
                parametersValue = DbConvert.Instance.ToByte(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Boolean:
                parametersValue = DbConvert.Instance.ToBoolean(parametersValue);
                return parametersValue;

            case DbType.Currency:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Date:
                parametersValue = DbConvert.Instance.ToDateTime(parametersValue);
                return parametersValue;

            case DbType.DateTime:
                parametersValue = DbConvert.Instance.ToDateTime(parametersValue);
                return parametersValue;

            case DbType.Decimal:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Double:
                parametersValue = DbConvert.Instance.ToDouble(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Guid:
            case DbType.Object:
            case DbType.SByte:
            case DbType.String:
            case DbType.Time:
            case DbType.UInt16:
            case DbType.UInt32:
            case DbType.UInt64:
                return parametersValue;

            case DbType.Int16:
                parametersValue = DbConvert.Instance.ToInt16(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Int32:
                parametersValue = DbConvert.Instance.ToInt32(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Int64:
                parametersValue = DbConvert.Instance.ToInt64(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.Single:
                parametersValue = DbConvert.Instance.ToSingle(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;

            case DbType.VarNumeric:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(parametersValue));
                return parametersValue;
        }

        return parametersValue;
    }

    public static string FormatDatetimeAsString(this IDapperContext context, DateTime dateTime)
    {
        if (context.Factory.GetType().Name.Contains("SqlClient"))
        {
            return $"CONVERT(datetime, '{dateTime:yyyy-MM-ddTHH:mm:ss.mmm}', 126)";
        }
        else
        {
            if (context.DatabaseModel.FormatDatetimeAsString != null)
            {
                context.DatabaseModel.FormatDatetimeAsString.Invoke(dateTime);
            }
        }

        return $"'{dateTime:s}'";
    }

    public static string? FormatSql(this IDapperContext database, string? commandText, object?[]? values)
    {
        var sql = database.SetParametersInSql(
            ParameterReplacerHelper.ReplaceAnonymousParameters<DbParameter>(database, commandText, 0, out _,
                values),
            values ?? new object[0]);
        if (sql?.Length >= 500)
        {
            return sql;
        }

        return new SqlFormatter().Format(sql);
    }

    public static string? MergeValueAsString(this IDapperContext context, object? value)
    {
        return context.MergeValueAsString(value, new DateTime(1800, 1, 1));
    }

    public static string? MergeValueAsString(this IDapperContext context, object? value, DateTime minimumDateTime)
    {
        string? placeHolder;
        if (value == null || value == DBNull.Value)
        {
            placeHolder = "NULL";
        }
        else if (value is DateTimeOffset offset)
        {
            placeHolder = $"'{offset}'";
        }
        else if (value is DateTime)
        {
            placeHolder = context.FormatDatetimeAsString(minimumDateTime);
        }
        else if (value is bool b)
        {
            placeHolder = $"{(b ? 1 : 0)}";
        }
        else if (value is string s)
        {
            placeHolder = $"'{s.Replace("'", "''")}'";
        }
        else
        {
            placeHolder = Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        return placeHolder;
    }

    public static string ProcessCommandText(this IDapperContext database, string commandText, string? tableName,
        bool useParameters,
        DbParameter[]? parameters)
    {
        var text = useParameters
            ? commandText
            : string.Format(commandText,
                database.ArrangeParameters(parameters, tableName, out _)??(object)string.Empty);
        return text;
    }

    public static string? SetParametersInSql(this IDapperContext dataBase, string? commandText, object?[]? values)
    {
        var offset = -1;
        for (var i = values?.Length ?? -1; i >= 0; i--)
        {
            var indexOf = ParameterHandler.GetParameterIndex(commandText, EscapeUtility.Escape(i.ToString()));
            if (indexOf < 0)
            {
                offset = i;
            }
            else
            {
                break;
            }
        }

        if (offset >= 0)
        {
            ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref offset);
        }

        var strings = values?.Select(dataBase.ValueAsString).ToArray();
        if (strings != null)
        {
            var parameterValues = strings.Select(s => (object?)s).ToArray();
            var initialOffset = 0;
            var replaceAnonymousParameters =
                ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
            return string.Format(replaceAnonymousParameters??String.Empty, parameterValues);
        }

        return null;
    }

    public static object?[] ToParameterValues<T>(this IDapperContext database, T[]? parameters) where T : DbParameter
    {
        return parameters?.Select(p =>
                       p.Value == DBNull.Value ? null : (object?)database.MergeValueAsString(p.Value))
                   .ToArray() ??
               new object?[0];
    }

    public static void ValidateFields(this IDapperContext database, DbParameter[]? parameters, string? tableName)
    {
        var fieldName = database.ValidateSetDataFromTableName(parameters, tableName);
        if (fieldName != null)
        {
            throw new DapperContextException($"Update failed for field: {fieldName}");
        }
    }

    public static string? ValidateSetDataFromTableName(this IDapperContext context, DbParameter[]? parameters,
        string? tableName)
    {
        string?[] fieldNames = context.GetColumnNames(tableName).ToArray();
        var fieldTypes = context.GetColumnTypes(tableName);
        var columnSizes = context.GetColumnSizes(tableName);
        return context.DoValidate(parameters, fieldNames, fieldTypes, columnSizes);
    }

    private static string? DoValidate(this IDapperContext _dapper, IEnumerable<DbParameter>? parameters,
        string?[] fieldNames, Type[] fieldTypes,
        int[] columnSizes)
    {
        foreach (var t in parameters??new DbParameter[0])
        {
            for (var j = 0; j < fieldNames.Length; j++)
            {
                if (t.SourceColumn == fieldNames[j] ||
                    _dapper.DatabaseModel.ConvertNamesToUpperCase &&
                    t.SourceColumn.ToUpper() == fieldNames[j]?.ToUpper())
                {
                    if (t.Value != null && t.Value is string)
                    {
                        t.Value = ((string)t.Value).TrimEnd();
                    }

                    var str = t.Value == DBNull.Value ? string.Empty : Convert.ToString(t.Value);
                    if (fieldTypes[j] == typeof(string) && columnSizes[j] > 0 &&
                        columnSizes[j] < str.Length)
                    {
                        return fieldNames[j];
                    }

                    break;
                }
            }
        }

        return null;
    }
}