using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static class SqlTableCreator
{
    public static string GetCreateFromDataTableSql(this IDapperContext dapperContext, string tableName, DataTable? table)
    {
        var sql = "CREATE TABLE " + dapperContext.EncloseInIdentifiers(tableName) + " (\n";
        foreach (DataColumn column in table.Columns)
        {
            sql += dapperContext.EncloseInIdentifiers(column.ColumnName) + " " +
                   SqlGetType(dapperContext, column, column.MaxLength) +
                   (column.AllowDBNull ? " NULL " : " NOT NULL ") + ", \n";
        }

        sql = sql.TrimEnd(',', '\n') + "\n";
        if (table.PrimaryKey.Length > 0)
        {
            sql += "CONSTRAINT " + dapperContext.EncloseInIdentifiers("PK_" + tableName) +
                   " PRIMARY KEY CLUSTERED (";
            foreach (var column in table.PrimaryKey)
            {
                sql += dapperContext.EncloseInIdentifiers(column.ColumnName) + ",";
            }

            sql = sql.TrimEnd(',') + "))\n";
        }

        if (table.PrimaryKey.Length == 0 && !sql.EndsWith(")"))
        {
            sql += ")";
        }

        return sql;
    }

    public static string SqlGetType(this IDapperContext dapperContext, object type, int columnSize, int numericPrecision, int numericScale)
    {
        switch (type.ToString())
        {
            case "System.String":
                return $"{dapperContext.DatabaseModel.StringType}(" +
                       (columnSize == -1 ? "255" : columnSize > 8000 ? "MAX" : columnSize.ToString()) +
                       ")";

            case "System.Decimal":
                if (numericScale > 0)
                {
                    return $"{dapperContext.DatabaseModel.DecimalType}({numericPrecision}, {numericScale})";
                }
                else if (numericPrecision > 10)
                {
                    return $"{dapperContext.DatabaseModel.LongType}";
                }
                else
                {
                    return $"{dapperContext.DatabaseModel.IntType}";
                }

            case "System.Double":
                return $"{dapperContext.DatabaseModel.DoubleType}";
            case "System.Single":
                return $"{dapperContext.DatabaseModel.SingleType}";

            case "System.Int64":
                return $"{dapperContext.DatabaseModel.LongType}";

            case "System.Int16":
                return $"{dapperContext.DatabaseModel.ShortType}";
            case "System.Int32":
                return $"{dapperContext.DatabaseModel.IntType}";

            case "System.DateTime":
                return $"{dapperContext.DatabaseModel.DateType}";

            case "System.Boolean":
                return $"{dapperContext.DatabaseModel.BoolType}";

            case "System.Byte":
                return $"{dapperContext.DatabaseModel.TinyIntType}";

            case "System.Guid":
                return $"{dapperContext.DatabaseModel.GuidType}";


            default:
                throw new DapperContextException(type + " not implemented.");
        }
    }

    public static string SqlGetType(this IDapperContext dapperContext, DataColumn column, int columnSize = 0)
    {
        return SqlGetType(dapperContext, column.DataType, columnSize == 0 ? column.MaxLength : columnSize, 10, 2);
    }
}