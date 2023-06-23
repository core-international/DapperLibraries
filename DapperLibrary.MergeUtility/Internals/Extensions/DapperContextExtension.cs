using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using CoreLibrary.Utility.Conversion;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Internals.Base;
using DapperLibrary.Internals.Data.Helpers;
using DapperLibrary.Internals.Data.Mapping;
using DapperLibrary.Internals.DataAccess;
using DapperLibrary.Model;
using DapperLibrary.Models;
using StandardProviders = DapperLibrary.Internals.Data.Mapping.StandardProviders;

#if NETSTANDARD
using Microsoft.Data.SqlClient;
#else
using System.Data.SqlClient;
#endif

namespace DapperLibrary.Internals.Extensions
{
    internal static class DapperContextExtension
    {
        public static string PrepareCommandText(this DapperContext database, string commandText, int initialOffset, bool useParameters)
        {
            return useParameters
                ? ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset)
                : commandText;
        }

        public static string ReplaceAnonymousParametersSavingOffset(this DapperContext database, string commandText,
            int initialOffset)
        {
            commandText = ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
            return commandText;
        }

        public static string MakePrimaryKeysWhere(this DapperContext database, string[] primaryKeys,
            params DbParameter[] parameters)
        {
            return database.MakePrimaryKeysWhere(primaryKeys, null, parameters, 0, false);
        }

        public static int CreateTableAsSelect(this DapperContext database, string tableName, ref string sqlText,
            params object[] parameters)
        {
            sqlText = CreateTableAsSelectText(database, tableName, sqlText);

            var offset = 0;
            sqlText = ParameterReplacerHelper.ReplaceAnonymousParameters(sqlText, ref offset);
            return database.SetData(sqlText, parameters);
        }

        public static string CreateTableAsSelectText(DapperContext database, string tableName, string sqlText)
        {
            if (database.Factory.ProviderType.Namespace == typeof(SqlCommand).Namespace)
            {
                return Data.Mapping.StandardProviders.GetSqlClientCreateTableAsSelectText(database, tableName, sqlText);
            }

            if (database.Factory.ProviderType.Namespace == StandardProviders.OleDb)
            {
                return Data.Mapping.StandardProviders.GetOleDbCreateTableAsSelectText(database, tableName, sqlText);
            }

            if (database.Factory.ProviderType.Namespace != StandardProviders.Odbc)
            {
                return Data.Mapping.StandardProviders.GetOdbcCreateTableAsSelectText(database, tableName, sqlText);
            }

            return database.Factory.CreateTableAsSelect.Invoke(tableName, sqlText);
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
                    : "";
                var comma = index < dataColumns.Length - 1 ? "," : "";
                var dbType = ToDbTypeHelper.ToDbType(dataBase, dataColumn.DataType, out var dateTimeOffsetType)
                    .ToString();
                if (!string.IsNullOrEmpty(dateTimeOffsetType))
                {
                    dbType = dateTimeOffsetType;
                }

                var type = dataColumn.DataType == typeof(string) ? $"({stringSize})" :
                    dataColumn.DataType == typeof(decimal) ? $"({digits}, {decimals})" : "";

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

        public static string MakePrimaryKeysWhere(this DapperContext _database, string[] primaryKeys, Operators[] operators,
            DbParameter[] parameters, int initialOffset, bool useParameterName)
        {
            var whereSql = "";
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

            if (whereSql == "")
            {
                whereSql = "(1=1)";
            }

            return whereSql;
        }

        private static string GetParameterName(DbParameter[] parameters, int initialOffset, int i,
            bool useParameterName)
        {
            if (useParameterName)
            {
                return parameters[i + initialOffset].ParameterName;
            }

            return ParameterReplacerHelper.GetAsParameterIndex(i + initialOffset);
        }

        public static void GetPrimaryKeyParameters(this DapperContext database, int rowIndex,
            string[] primaryKeys,
            KeyValuePair<string, object>[] otherFieldValues,
            DataRow[] sourceDataTableRows, out DbParameter[] parameters)
        {
            parameters = new DbParameter[primaryKeys.Length];
            var index = 0;
            for (var i = 0; i < primaryKeys.Length; i++)
            {
                var found = false;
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

        public static DataTable SelectRowByColumnNames(this DapperContext database, string tableName,
            Dictionary<string, object> columnNames, string[] selectList)
        {
            var sqlSelect = $"SELECT * FROM {database.EncloseInIdentifiers(tableName)}";
            var join = selectList == null ? "*" : string.Join(", ", selectList);
            sqlSelect =
                $"SELECT {join} FROM {database.EncloseInIdentifiers(tableName)}";
            var where = string.Join(" AND ",
                columnNames.Keys.Select(p =>
                    $"{database.EncloseInIdentifiers(p)}={database.ValueAsString(columnNames[p])}")
#if NET35
                    .ToArray()
#endif
            );

            var dataTableFromSelect = database.GetDataTable($"{sqlSelect} WHERE {where}");
            return dataTableFromSelect;
        }

        public static object[] ArrangeParameters<T>(this DapperContext database, T[] parameters, string tableName,
            out string[] columnsUsedInWhere) where T : DbParameter
        {
            object[] values;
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

        public static T[] ArrangeParameters<T>(this DapperContext database, T[] parameters, string[] fieldNames,
            Type[] fieldTypes, out object[] parameterValues) where T : DbParameter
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
                    for (var j = 0; j <= fieldNames.Length - 1; j++)
                    {
                        if (parameters[i].SourceColumn == fieldNames[j] &&
                            (parameters[i].Value == null || Convert.ToString(parameters[i].Value) == ""))
                        {
                            parameters[i].Value = DBNull.Value;
                        }

                        if (parameters[i].SourceColumn == fieldNames[j])
                        {
                            parameters[i].DbType = DbTypeMapper.Instance.ToDbType(fieldTypes[j]);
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

        public static string FormatDatetimeAsString(this DapperContext context, DateTime dateTime)
        {
            if (context.Factory.GetType().Name.Contains("SqlClient"))
            {
                return $"CONVERT(datetime, '{dateTime.ToString("yyyy-MM-ddTHH:mm:ss.mmm")}', 126)";
            }
            else
            {
                if (context.DatabaseModel.FormatDatetimeAsString != null)
                {
                    context.DatabaseModel.FormatDatetimeAsString.Invoke(dateTime);
                }
            }

            return $"'{dateTime.ToString("s")}'";
        }

        public static string FormatSql(this DapperContext database, string commandText, object[] values)
        {
            var sql = database.SetParametersInSql(ParameterReplacerHelper.ReplaceAnonymousParameters<DbParameter>(database, commandText, 0, out _,
                    values ?? new object[0]),
                values ?? new object[0]);
            if (sql.Length >= 500)
            {
                return sql;
            }

            return new SqlFormatter().Format(sql);
        }

        public static string ValueAsString(this DapperContext context, object value)
        {
            return context.ValueAsString(value, new DateTime(1800, 1, 1));
        }

        public static string ValueAsString(this DapperContext context, object value, DateTime minimumDateTime)
        {
            string placeHolder;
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

        public static string ProcessCommandText(this DapperContext database, string commandText, string tableName,
            bool useParameters,
            DbParameter[] parameters)
        {
            var text = useParameters
                ? commandText
                : string.Format(commandText,
                    database.ArrangeParameters(parameters, tableName, out _));
            return text;
        }

        public static string SetParametersInSql(this DapperContext dataBase, string commandText, object[] values)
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
                var parameterValues = strings.Select(s => (object)s).ToArray();
                var initialOffset = 0;
                var replaceAnonymousParameters =
                    ParameterReplacerHelper.ReplaceAnonymousParameters(commandText, ref initialOffset);
                return string.Format(replaceAnonymousParameters, parameterValues);
            }

            return null;
        }

        public static object[] ToParameterValues<T>(this DapperContext database, T[] parameters) where T : DbParameter
        {
            return parameters?.Select(p =>
                           p.Value == DBNull.Value ? null : (object)database.ValueAsString(p.Value))
                       .ToArray() ??
                   new object[0];
        }

        public static void ValidateFields(this DapperContext database, DbParameter[] parameters, string tableName)
        {
            var fieldName = database.ValidateSetDataFromTableName(parameters, tableName);
            if (fieldName != null)
            {
                throw new DapperContextException($"Update failed for field: {fieldName}");
            }
        }

        public static string ValidateSetDataFromTableName(this DapperContext context, DbParameter[] parameters,
            string tableName)
        {
            var fieldNames = context.GetColumnNames(tableName).ToArray();
            var fieldTypes = context.GetColumnTypes(tableName);
            var columnSizes = context.GetColumnSizes(tableName);
            return context.DoValidate(parameters, fieldNames, fieldTypes, columnSizes);
        }

        private static string DoValidate(this DapperContext _dapper, IEnumerable<DbParameter> parameters,
            string[] fieldNames, Type[] fieldTypes,
            int[] columnSizes)
        {
            foreach (var t in parameters)
            {
                for (var j = 0; j < fieldNames.Length; j++)
                {
                    if (t.SourceColumn == fieldNames[j] ||
                        _dapper.DatabaseModel.ConvertNamesToUpperCase &&
                         t.SourceColumn.ToUpper() == fieldNames[j].ToUpper())
                    {
                        if (t.Value != null && t.Value is string)
                        {
                            t.Value = ((string)t.Value).TrimEnd();
                        }

                        var str = t.Value == DBNull.Value ? "" : Convert.ToString(t.Value);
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