using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

public static class SqlTableCreator
{
    extension(IDapperContext dapperContext)
    {
        public string GetCreateTableFromDataTable(string tableName, DataTable? table)
        {
            var sql = "CREATE TABLE " + dapperContext.DatabaseModel.EncloseInIdentifiers(tableName) + " (\n";
            foreach (var column in table?.Columns.Cast<DataColumn>() ?? [])
            {
                sql += dapperContext.DatabaseModel.EncloseInIdentifiers(column.ColumnName) + " " +
                       GetDbTypeFromType(dapperContext, column, column.MaxLength) +
                       (column.AllowDBNull ? " NULL " : " NOT NULL ") + ", \n";
            }

            sql = sql.TrimEnd(',', ' ', '\t', '\n');
            sql = $"{sql}\n";
            if (table?.PrimaryKey.Length > 0)
            {
                sql += "CONSTRAINT " + dapperContext.DatabaseModel.EncloseInIdentifiers("PK_" + tableName) +
                       " PRIMARY KEY CLUSTERED (";
                foreach (var column in table.PrimaryKey)
                {
                    sql += dapperContext.DatabaseModel.EncloseInIdentifiers(column.ColumnName) + ",";
                }

                sql = sql.TrimEnd(',') + "))\n";
            }

            if ((table?.PrimaryKey.Length ?? 0) == 0 && !sql.EndsWith(")"))
            {
                sql += ")";
            }

            return sql;
        }

        public string GetDbTypeFromType(Type type, int columnSize, int numericPrecision, int numericScale)
        {
            switch (type.ToString())
            {
                case "System.String":
                    var varChar = !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.VarChar)
                        ? dapperContext.DatabaseModel.Types.VarChar
                        : $"{dapperContext.DatabaseModel.EnumTypes.VarChar}({{0}})";
                    return string.Format(varChar,
                        (columnSize <= 0 ? "255" : columnSize > 8000 ? "MAX" : columnSize.ToString()));

                case "System.Byte[]":
                    var binary = !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Binary)
                        ? dapperContext.DatabaseModel.Types.Binary
                        : $"{dapperContext.DatabaseModel.EnumTypes.Binary}({{0}})";
                    return string.Format($"{binary}", columnSize == 0 ? 16 : columnSize);

                case "System.Guid":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Guid)
                        ? dapperContext.DatabaseModel.Types.Guid
                        : $"{dapperContext.DatabaseModel.EnumTypes.Guid}";

                case "System.Decimal":
                    if (numericScale < 0)
                    {
                        numericScale = 0;
                    }
                    if (numericPrecision < 0)
                    {
                        numericPrecision = 0;
                    }
                    if (numericScale > 0)
                    {
                        var @decimal = !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Decimal)
                            ? (dapperContext.DatabaseModel.Types.Decimal.Contains("(") ? dapperContext.DatabaseModel.Types.Decimal : $"{dapperContext.DatabaseModel.Types.Decimal}({{0}}, {{1}})")
                            : $"{dapperContext.DatabaseModel.EnumTypes.Decimal}({{0}}, {{1}})";
                        return string.Format(@decimal, numericPrecision, numericScale);
                    }

                    if (numericPrecision > 10)
                    {
                        return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Int64)
                            ? dapperContext.DatabaseModel.Types.Int64
                            : $"{dapperContext.DatabaseModel.EnumTypes.Int64}";
                    }
                    if (dapperContext.DatabaseModel.Types.Decimal != null && !dapperContext.DatabaseModel.Types.Decimal.Contains("("))
                    {
                        return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Decimal)
                        ? dapperContext.DatabaseModel.Types.Decimal
                        : $"{dapperContext.DatabaseModel.EnumTypes.Decimal}";
                    }
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Int32)
                        ? dapperContext.DatabaseModel.Types.Int32
                        : $"{dapperContext.DatabaseModel.EnumTypes.Int32}";

                case "System.Double":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Double)
                        ? dapperContext.DatabaseModel.Types.Double
                        : $"{dapperContext.DatabaseModel.EnumTypes.Double}";

                case "System.Single":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Single)
                        ? dapperContext.DatabaseModel.Types.Single
                        : $"{dapperContext.DatabaseModel.EnumTypes.Single}";

                case "System.UInt64":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.UInt64)
                        ? dapperContext.DatabaseModel.Types.UInt64
                        : $"{dapperContext.DatabaseModel.EnumTypes.UInt64}";

                case "System.Int64":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Int64)
                        ? dapperContext.DatabaseModel.Types.Int64
                        : $"{dapperContext.DatabaseModel.EnumTypes.Int64}";

                case "System.UInt32":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.UInt32)
                        ? dapperContext.DatabaseModel.Types.UInt32
                        : $"{dapperContext.DatabaseModel.EnumTypes.UInt32}";

                case "System.Int32":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Int32)
                        ? dapperContext.DatabaseModel.Types.Int32
                        : $"{dapperContext.DatabaseModel.EnumTypes.Int32}";

                case "System.UInt16":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.UInt16)
                        ? dapperContext.DatabaseModel.Types.UInt16
                        : $"{dapperContext.DatabaseModel.EnumTypes.UInt16}";

                case "System.Int16":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Int16)
                        ? dapperContext.DatabaseModel.Types.Int16
                        : $"{dapperContext.DatabaseModel.EnumTypes.Int16}";

                case "System.Byte":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Byte)
                        ? dapperContext.DatabaseModel.Types.Byte
                        : $"{dapperContext.DatabaseModel.EnumTypes.Byte}";

                case "System.SByte":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.SByte)
                        ? dapperContext.DatabaseModel.Types.SByte
                        : $"{dapperContext.DatabaseModel.EnumTypes.SByte}";

                case "System.Boolean":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.Bool)
                        ? dapperContext.DatabaseModel.Types.Bool
                        : $"{dapperContext.DatabaseModel.EnumTypes.Bool}";

                case "System.DateTime":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.DateTime)
                        ? dapperContext.DatabaseModel.Types.DateTime
                        : $"{dapperContext.DatabaseModel.EnumTypes.DateTime}";

                case "System.DateTimeOffset":
                    return !string.IsNullOrEmpty(dapperContext.DatabaseModel.Types.DateTimeOffset)
                        ? dapperContext.DatabaseModel.Types.DateTimeOffset
                        : $"{dapperContext.DatabaseModel.EnumTypes.DateTimeOffset}";

                default:
                    throw new DapperContextException(type + " not implemented.");
            }
        }

        public string GetDbTypeFromType(DataColumn column, int columnSize = 0)
        {
            return GetDbTypeFromType(dapperContext, column.DataType, columnSize == 0 ? column.MaxLength : columnSize, 10, 2);
        }
    }
}