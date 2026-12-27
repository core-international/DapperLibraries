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
#endif
using System;
using System.Collections.Generic;
#if NET35 || NET40 || NET45
using System.Data.SqlClient;
#endif
using System.Globalization;
using System.Linq;
using System.Text;
using CoreLibrary.Utility.Conversion;
using DapperLibrary.Base;
using DapperLibrary.Data.Helpers;
using DapperLibrary.Data.Mapping;
using DapperLibrary.DataAccess;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;

#if NETSTANDARD
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
#else
#endif

namespace DapperLibrary.Extensions;

internal static class DapperContextExtension
{
    extension(IDapperContext context)
    {
        public string PrepareCommandText(string? commandText,
            int initialOffset, bool useParameters)
        {
            return useParameters
                ? ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset) ??
                  String.Empty
                : commandText ?? String.Empty;
        }

        public string? ReplaceAnonymousParametersSavingOffset(string? commandText,
            int initialOffset)
        {
            commandText = ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
            return commandText;
        }

        public string MakePrimaryKeysWhere(string?[]? primaryKeys,
            params DbParameter?[]? parameters)
        {
            if (primaryKeys != null)
            {
                return context.MakePrimaryKeysWhere(primaryKeys, null, parameters, 0,
                    false);
            }
            return String.Empty;
        }

        public int CreateTableAsSelect(string tableName, ref string? sqlText,
            params object?[] parameters)
        {
            sqlText = CreateTableAsSelectText(context, tableName, sqlText);

            var offset = 0;
            sqlText = ParameterReplacerHelper.ReplaceAnonymousParameters(sqlText, ref offset);
            return context.Operations.SetData(sqlText, parameters);
        }
    }

    public static string CreateTableAsSelectText(IDapperContext context, string tableName, string? sqlText)
    {
        sqlText ??= String.Empty;
        var standardProviders = new StandardProviders();
        if (((DapperContext)context).Factory.ProviderTypeNamespace == typeof(SqlCommand).Namespace)
        {
            return standardProviders.GetSqlClientCreateTableAsSelectText(context, tableName, sqlText);
        }

        if (((DapperContext)context).Factory.ProviderTypeNamespace == StandardProviders.OleDb)
        {
            return standardProviders.GetOleDbCreateTableAsSelectText(context, tableName, sqlText);
        }

        if (((DapperContext)context).Factory.ProviderTypeNamespace != StandardProviders.Odbc)
        {
            return standardProviders.GetOdbcCreateTableAsSelectText(context, tableName, sqlText);
        }

        return ((DapperContext)context).Factory.CreateTableAsSelect?.Invoke(tableName, sqlText) ?? string.Empty;
    }

    public static void CreateTableAsSelect(this IDapperContext context, DataTable dataTable, int digits = 14,
        int decimals = 2, string stringSize = "4000")
    {
        var dataColumns = dataTable.Columns.Cast<DataColumn>().ToArray();
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine($"CREATE TABLE {context.DatabaseModel.EncloseInIdentifiers(dataTable.TableName)} (");
        for (var index = 0; index < dataColumns.Length; index++)
        {
            var dataColumn = dataColumns[index];
            var notNullOrDefault = dataTable.PrimaryKey.Select(c => c.ColumnName).Contains(dataColumn.ColumnName)
                ? "NOT NULL"
                : string.Empty;
            var comma = index < dataColumns.Length - 1 ? "," : string.Empty;
            var dbType = context.ToDbType(dataColumn.DataType, out var dateTimeOffsetType)
                ?.ToString();
            if (!string.IsNullOrEmpty(dateTimeOffsetType))
            {
                dbType = dateTimeOffsetType;
            }

            var type = dataColumn.DataType == typeof(string) ? $"({stringSize})" :
                dataColumn.DataType == typeof(decimal) ? $"({digits}, {decimals})" : string.Empty;

            stringBuilder.AppendLine(
                $"{context.DatabaseModel.EncloseInIdentifiers(dataColumn.ColumnName)} {dbType}{type} {notNullOrDefault}{comma}");
        }

        if (dataTable.PrimaryKey.Length > 0)
        {
            stringBuilder.AppendLine("PRIMARY KEY (");
            for (var index = 0; index < dataTable.PrimaryKey.Length; index++)
            {
                var dataColumn = dataTable.PrimaryKey[index];
                stringBuilder.Append(context.DatabaseModel.EncloseInIdentifiers(dataColumn.ColumnName));
                if (index < dataTable.PrimaryKey.Length - 1)
                {
                    stringBuilder.Append(", ");
                }
            }

            stringBuilder.AppendLine(")");
        }

        stringBuilder.AppendLine(")");
        context.Operations.SetData(stringBuilder.ToString());
    }

    public static string MakePrimaryKeysWhere(this IDapperContext _database, string?[] primaryKeys,
        Operators[]? operators, DbParameter?[]? parameters, int initialOffset, bool useParameterName)
    {
        var whereSql = string.Empty;
        for (var i = 0; i < primaryKeys.Length; i++)
        {
            if (operators == null || operators[i] == Operators.Equal)
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql,
                    $"({_database.DatabaseModel.EncloseInIdentifiers(primaryKeys[i])} = {GetParameterName(parameters,
                        initialOffset, i, useParameterName)} OR (",
                    _database.DatabaseModel.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NULL AND {GetParameterName(parameters, initialOffset, i,
                        useParameterName)} IS NULL))"
                });
            }
            else if (operators[i] == Operators.NotEqual)
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql,
                    $"({_database.DatabaseModel.EncloseInIdentifiers(primaryKeys[i])} != {GetParameterName(parameters, initialOffset, i, useParameterName)} OR (",
                    _database.DatabaseModel.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NULL AND {GetParameterName(parameters, initialOffset, i,
                        useParameterName)} IS NOT NULL) OR (",
                    _database.DatabaseModel.EncloseInIdentifiers(primaryKeys[i]),
                    $" IS NOT NULL AND {GetParameterName(parameters, initialOffset, i,
                        useParameterName)} IS NULL))"
                });
            }
            else
            {
                whereSql = string.Concat(new object[]
                {
                    whereSql, $"({_database.DatabaseModel.BeginDelimiter + primaryKeys[i] +
                                  _database.DatabaseModel.EndDelimiter} " +
                              $"{OperatorUtility.ToString(operators[i])} {GetParameterName(parameters,
                                  initialOffset, i, useParameterName)})"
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
            return parameters?[i + initialOffset]?.ParameterName ?? String.Empty;
        }

        return ParameterReplacerHelper.GetAsParameterIndex(i + initialOffset);
    }

    public static void GetPrimaryKeyParameters(this IDapperContext context, int rowIndex,
        string[]? primaryKeys, KeyValuePair<string, object>[]? otherFieldValues,
        DataRow[] sourceDataTableRows, out DbParameter?[]? parameters)
    {
        parameters = new DbParameter?[primaryKeys?.Length ?? 0];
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
                            ((DapperContext)context).ParameterUtility
                                .GetParameter(primaryKeys[index], default, t.Value);
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                parameters[i] =
                    ((DapperContext)context).ParameterUtility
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
        var sqlSelect = $"SELECT {join} FROM {database.DatabaseModel.EncloseInIdentifiers(tableName)}";
        var where = string.Join(" AND ",
            columnNames.Keys.Select(p =>
                $"{database.DatabaseModel.EncloseInIdentifiers(p)}={database.MergeValueAsString(columnNames[p])}")
#if NET35
                    .ToArray()
#endif
        );

        var dataTableFromSelect = database.Operations.GetDataTable($"{sqlSelect} WHERE {where}");
        return dataTableFromSelect;
    }

    extension(IDapperContext context)
    {
        public object?[]? ArrangeParameters<T>(T[]? parameters, string? tableName,
            out string[]? columnsUsedInWhere) where T : DbParameter
        {
            object?[]? values;
            columnsUsedInWhere = null;
            if (string.IsNullOrEmpty(tableName))
            {
                values = parameters != null ? (from p in parameters select p.Value).ToArray() : null;
            }
            else
            {
                var dapperSchema = ((DapperContext)context).DapperSchema;
                var typeArray = dapperSchema.GetColumnTypes(tableName);
                columnsUsedInWhere = dapperSchema.GetPrimaryKeyColumnNames(tableName).ToArray();
                var strArray = dapperSchema.GetColumnNames(tableName).ToArray();

                context.ArrangeParameters(parameters, strArray, typeArray, out var parameterValues);
                values = parameterValues;
            }

            return values;
        }

        public T[]? ArrangeParameters<T>(T[]? parameters, string[]? fieldNames,
            Type[]? fieldTypes, out object?[]? parameterValues) where T : DbParameter?
        {
            if (parameters == null)
            {
                parameterValues = null;
                return null;
            }

            for (var i = 0; i <= parameters.Length - 1; i++)
            {
                if (parameters[i] is not { Value: null } && parameters[i]?.Value.GetType() ==
                    typeof(SelectDefinition))
                {
                    var scalar = parameters[i]?.Value;
                    if (scalar != null)
                    {
                        parameters[i]?.Value = context.Operations.GetScalar<object>(((SelectDefinition)
                            scalar).SqlSelect);
                    }
                }
                else
                {
                    if (fieldNames != null)
                    {
                        for (var j = 0; j <= fieldNames.Length - 1; j++)
                        {
                            if (parameters[i]?.SourceColumn == fieldNames[j] &&
                                (parameters[i]?.Value == null ||
                                 Convert.ToString(parameters[i]?.Value) == string.Empty))
                            {
                                parameters[i]?.Value = DBNull.Value;
                            }

                            if (parameters[i]?.SourceColumn == fieldNames[j])
                            {
                                if (fieldTypes != null)
                                {
                                    parameters[i]?.DbType = DbTypeMapper.Instance.ToDbType(fieldTypes[j]);
                                }

                                var value = parameters[i]?.Value;
                                var dbParameter = parameters[i];
                                if (value is string && parameters[i] is not { DbType: DbType.AnsiString } &&
                                    parameters[i] is not { DbType: DbType.AnsiStringFixedLength } &&
                                    dbParameter != null &&
                                    dbParameter.DbType !=
                                    DbType.StringFixedLength && parameters[i] is not
                                    {
                                        DbType:
                                        DbType.String
                                    } &&
                                    string.IsNullOrEmpty(DbConvert.Instance.ToString(value)))
                                {
                                    parameters[i]?.Value = DBNull.Value;
                                }

                                if (parameters[i]?.Value != DBNull.Value)
                                {
                                    var parameter = parameters[i];
                                    if (parameter != null)
                                    {
                                        var arrangeParameterValue = parameters[i]?.Value;
                                        if (arrangeParameterValue != null)
                                        {
                                            parameters[i]?.Value = ArrangeParameterValue(parameter.DbType,
                                                arrangeParameterValue);
                                        }
                                    }
                                }
                                else
                                {
                                    parameters[i]?.Value = DBNull.Value;
                                }

                                break;
                            }
                        }
                    }
                }
            }

            parameterValues = parameters.Select(p => p?.Value).ToArray();

            return parameters;
        }
    }

    public static object ArrangeParameterValue(DbType parametersDbType, object parametersValue)
    {
        switch (parametersDbType)
        {
            case DbType.Byte:
                parametersValue = DbConvert.Instance.ToByte(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.Boolean:
                parametersValue = DbConvert.Instance.ToBoolean(parametersValue);
                break;

            case DbType.Currency:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(
                    parametersValue));
                break;

            case DbType.Date:
                parametersValue = DbConvert.Instance.ToDateTime(parametersValue);
                break;

            case DbType.DateTime:
                parametersValue = DbConvert.Instance.ToDateTime(parametersValue);
                break;

            case DbType.Decimal:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(
                    parametersValue));
                break;

            case DbType.Double:
                parametersValue = DbConvert.Instance.ToDouble(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.Guid:
            case DbType.Object:
            case DbType.SByte:
            case DbType.String:
            case DbType.Time:
            case DbType.UInt16:
            case DbType.UInt32:
            case DbType.UInt64:
                break;

            case DbType.Int16:
                parametersValue = DbConvert.Instance.ToInt16(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.Int32:
                parametersValue = DbConvert.Instance.ToInt32(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.Int64:
                parametersValue = DbConvert.Instance.ToInt64(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.Single:
                parametersValue = DbConvert.Instance.ToSingle(CleanNumberHandler.CleanNumber(parametersValue));
                break;

            case DbType.VarNumeric:
                parametersValue = DbConvert.Instance.ToDecimal(CleanNumberHandler.CleanNumber(
                    parametersValue));
                break;
        }

        return parametersValue;
    }

    extension(IDapperContext context)
    {
        public string FormatDatetimeAsString(DateTime dateTime)
        {
            // A generic provider can front SQL Server, whose default format depends on the language of the login.
            if (((DapperContext)context).Factory.ClientFactory?.GetType().Name == "SqlClientFactory")
            {
                return AsStringExtensionInternal.FormatSqlServerDatetime(dateTime);
            }

            return context.DatabaseModel.FormatDatetimeAsString?.Invoke(dateTime) ?? $"'{dateTime:s}'";
        }

        public string? FormatSql(string? commandText, object?[]? values)
        {
            var sql = context.SetParametersInSql(
                context.ReplaceAnonymousParameters<DbParameter>(commandText, 0, out _, values),
                values ?? new object[0]);
            if (sql?.Length >= 500)
            {
                return sql;
            }

            return new SqlFormatter().Format(sql);
        }

        public string? MergeValueAsString(object? value)
        {
            return context.MergeValueAsString(value, new DateTime(1800, 1, 1));
        }

        public string? MergeValueAsString(object? value, DateTime minimumDateTime)
        {
            string? placeHolder;
            if (value == null || value == DBNull.Value)
            {
                placeHolder = "NULL";
            }
            else if (value is DateTimeOffset offset)
            {
                placeHolder = AsStringExtensionInternal.FormatDateTimeOffset(offset);
            }
            else if (value is DateTime dateTime)
            {
                placeHolder = context.FormatDatetimeAsString(dateTime < minimumDateTime ? minimumDateTime : dateTime);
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

        public string ProcessCommandText(string commandText, string? tableName,
            bool useParameters,
            DbParameter[]? parameters)
        {
            var text = useParameters
                ? commandText
                : string.Format(commandText,
                    context.ArrangeParameters(parameters, tableName, out _) ?? (object)string.Empty);
            return text;
        }

        public string? SetParametersInSql(string? commandText, object?[]? values)
        {
            var offset = -1;
            for (var i = values?.Length ?? -1; i >= 0; i--)
            {
                var indexOf = ParameterIndex.GetFromCommandText(commandText,
                    EscapeUtility.Escape(i.ToString()));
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

            var strings = values?.Select(i => AsStringExtensionInternal.ValueAsString(context, i)).ToArray();
            if (strings != null)
            {
                var parameterValues = strings.Select(s => (object?)s).ToArray();
                var initialOffset = 0;
                var replaceAnonymousParameters =
                    ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
                return string.Format(replaceAnonymousParameters ?? String.Empty, parameterValues);
            }

            return null;
        }

        public object?[] ToParameterValues<T>(T[]? parameters) where T : DbParameter
        {
            return parameters?.Select(p =>
                           p.Value == DBNull.Value ? null : (object?)context.MergeValueAsString(p.Value))
                       .ToArray() ??
                   new object?[0];
        }

        public void ValidateFields(DbParameter[]? parameters, string? tableName)
        {
            var fieldName = context.ValidateSetDataFromTableName(parameters, tableName);
            if (fieldName != null)
            {
                throw new DapperContextException($"Update failed for field: {fieldName}");
            }
        }

        public string? ValidateSetDataFromTableName(DbParameter[]? parameters,
            string? tableName)
        {
            var dapperSchema = ((DapperContext)context).DapperSchema;
            string?[] fieldNames = dapperSchema.GetColumnNames(tableName).ToArray();
            var fieldTypes = dapperSchema.GetColumnTypes(tableName);
            var columnSizes = dapperSchema.GetColumnSizes(tableName);
            return context.DoValidate(parameters, fieldNames, fieldTypes, columnSizes);
        }

        private string? DoValidate(IEnumerable<DbParameter>? parameters,
            string?[] fieldNames, Type[] fieldTypes,
            int[] columnSizes)
        {
            foreach (var t in parameters ?? new DbParameter[0])
            {
                for (var j = 0; j < fieldNames.Length; j++)
                {
                    if (t.SourceColumn == fieldNames[j] ||
                        context.DatabaseModel.ConvertNamesToUpperCase &&
                        t.SourceColumn.ToUpper() == fieldNames[j]?.ToUpper())
                    {
                        if (t.Value is string)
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
}