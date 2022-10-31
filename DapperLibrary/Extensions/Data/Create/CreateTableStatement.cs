#if NETSTANDARD || NET45 || NET40 || NET5_0 || NET6_0
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Create;

/// <summary>
///     CreateTableStatement class.
/// </summary>
public static class CreateTableStatement
{
    /// <summary>
    ///     Inspects a DataTable and return a SQL string that can be used to CREATE a TABLE in SQL Server.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public static string GetCreateTableSql(this DataTable table, int primaryKeySize, ILogger? logger = null)
    {
        var sql = new StringBuilder();
        var alterSql = new StringBuilder();

        sql.Append($"CREATE TABLE {table.TableName.EncloseInIdentifiers()} (");

        string GetColumnSize(int index)
        {
            return table.PrimaryKey.Select(c => c.ColumnName).Contains(table.Columns[index].ColumnName)
                ? primaryKeySize.ToString()
                : DatabaseModel.Instance.Max;
        }

        for (var i = 0; i < table.Columns.Count; i++)
        {
            var isNumeric = false;
            var usesColumnDefault = true;

            sql.Append($"\n\t{table.Columns[i].ColumnName.EncloseInIdentifiers()}");

            switch (table.Columns[i].DataType.ToString().ToUpper())
            {
                case "SYSTEM.BOOLEAN":
                    sql.Append($" {DatabaseModel.Instance.BitType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT16":
                    sql.Append($" {DatabaseModel.Instance.SmallIntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT32":
                    sql.Append($" {DatabaseModel.Instance.IntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.INT64":
                    sql.Append($" {DatabaseModel.Instance.BigIntType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.DATETIME":
                    sql.Append($" {DatabaseModel.Instance.DateTimeType}");
                    usesColumnDefault = false;
                    break;
                case "SYSTEM.BYTE":
                    sql.Append($" {DatabaseModel.Instance.TinyInt}");
                    isNumeric = true;
                    break;
                case "SYSTEM.STRING":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.TextType}");
                    }
                    else
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.VarCharType}", table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                            ? GetColumnSize(i)
                            : table.Columns[i].MaxLength.ToString());
                    }
                    break;
                case "SYSTEM.BYTE[]":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.VarBinary}[4000]");
                    }
                    else
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.VarBinary}",
                            table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                                ? GetColumnSize(i)
                                : table.Columns[i].MaxLength.ToString());
                    }
                    break;
                case "SYSTEM.CHAR":
                    if (string.IsNullOrEmpty(GetColumnSize(i)))
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.CharType}[4000]");
                    }
                    else
                    {
                        sql.AppendFormat($" {DatabaseModel.Instance.VarBinary}",
                            table.Columns[i].MaxLength <= 0 || table.Columns[i].MaxLength == int.MaxValue
                                ? GetColumnSize(i)
                                : "4000");
                    }
                    break;
                case "SYSTEM.SINGLE":
                    sql.Append(DatabaseModel.Instance.SingleType);
                    isNumeric = true;
                    break;
                case "SYSTEM.DOUBLE":
                    sql.Append($" {DatabaseModel.Instance.DoubleType}");
                    isNumeric = true;
                    break;
                case "SYSTEM.DECIMAL":
                    sql.AppendFormat($" {DatabaseModel.Instance.DecimalType}");
                    isNumeric = true;
                    break;
                default:
                    sql.AppendFormat($" {DatabaseModel.Instance.VarCharType}", table.Columns[i].MaxLength);
                    break;
            }

            if (table.Columns[i].AutoIncrement)
            {
                sql.AppendFormat(" IDENTITY({0},{1})",
                    table.Columns[i].AutoIncrementSeed,
                    table.Columns[i].AutoIncrementStep);
            }
            else
            {
                AddDefaultConstraint(table, i, usesColumnDefault, isNumeric, alterSql, logger);
            }

            if (!table.Columns[i].AllowDBNull)
            {
                sql.Append(" NOT NULL");
            }

            sql.Append(",");
        }

        AddPrimaryKeyConstraint(table, sql);

        sql.AppendFormat("\n);\n{0}", alterSql);

        return sql.ToString();
    }

    /// <summary>
    ///     Adds the default.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="i">The i.</param>
    /// <param name="alterSql">The alter SQL.</param>
    /// <param name="logger">The logger.</param>
    private static void AddDefault(DataTable table, int i, StringBuilder alterSql, ILogger? logger)
    {
        // Default values on Date columns, e.g., "DateTime.Now" will not translate to SQL.
        // This inspects the caption for a simple XML string to see if there is a SQL compliant default value, e.g., "GETDATE()".
        try
        {
            var xml = new XmlDocument();

            xml.LoadXml(table.Columns[i].Caption);

            alterSql.Append(
                $"\nALTER TABLE {table.TableName.EncloseInIdentifiers()} ADD CONSTRAINT " +
                $"[DF_{table.TableName.ReplaceNonAlphaNumeric()}_{table.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}]  DEFAULT " +
                $"({xml.GetElementsByTagName("defaultValue")[0]?.InnerText ?? "NULL"}) FOR {table.Columns[i].ColumnName.EncloseInIdentifiers()};");
        }
        catch (Exception ex)
        {
            if (logger != null)
            {
                logger.LogError(0, ex, ex.Message);
            }
            else
            {
                throw;
            }
        }
    }

    /// <summary>
    ///     Adds the default constraint.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="i">The i.</param>
    /// <param name="usesColumnDefault">if set to <c>true</c> [uses column default].</param>
    /// <param name="isNumeric">if set to <c>true</c> [is numeric].</param>
    /// <param name="alterSql">The alter SQL.</param>
    /// <param name="logger">The logger.</param>
    private static void AddDefaultConstraint(DataTable table, int i, bool usesColumnDefault,
        bool isNumeric, StringBuilder alterSql, ILogger? logger = null)
    {
        // DataColumns will add a blank DefaultValue for any AutoIncrement column. 
        // We only want to create an ALTER statement for those columns that are not set to AutoIncrement. 
        if (table.Columns[i].DefaultValue != DBNull.Value)
        {
            if (usesColumnDefault)
            {
                if (isNumeric)
                {
                    alterSql.Append(
                        $"\nALTER TABLE {table.TableName.EncloseInIdentifiers()} ADD CONSTRAINT " +
                        $"[DF_{table.TableName.ReplaceNonAlphaNumeric()}_{table.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}] " +
                        $"DEFAULT ({table.Columns[i].DefaultValue}) FOR {table.Columns[i].ColumnName.EncloseInIdentifiers()};");
                }
                else
                {
                    alterSql.Append(
                        $"\nALTER TABLE {table.TableName.EncloseInIdentifiers()} ADD CONSTRAINT " +
                        $"[DF_{table.TableName.ReplaceNonAlphaNumeric()}_{table.Columns[i].ColumnName.ReplaceNonAlphaNumeric()}] " +
                        $"DEFAULT ('{table.Columns[i].DefaultValue}') FOR {table.Columns[i].ColumnName.EncloseInIdentifiers()};");
                }
            }
            else
            {
                AddDefault(table, i, alterSql, logger);
            }
        }
    }

    /// <summary>
    ///     Adds the primary key constraint.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <param name="sql">The SQL.</param>
    private static void AddPrimaryKeyConstraint(DataTable table, StringBuilder sql)
    {
        if (table.PrimaryKey.Length > 0)
        {
            var primaryKeySql = new StringBuilder();

            primaryKeySql.Append($"\n\tCONSTRAINT PK_{table.TableName.ReplaceNonAlphaNumeric()} PRIMARY KEY (");

            foreach (var column in table.PrimaryKey)
            {
                primaryKeySql.Append($"{column.ColumnName.EncloseInIdentifiers()},");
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
}