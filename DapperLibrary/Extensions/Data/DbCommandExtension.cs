using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     DbCommandExtension class.
/// </summary>
public static class DbCommandExtension
{
    /// <summary>
    ///     Creates the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="logger">The logger.</param>
    public static void CreateDataTable(this IDbCommand dbCommand, DataTable dataTable,
        int primaryKeySize, ILogger? logger)
    {
        var createTableSql = dataTable.GetCreateTableSql(primaryKeySize, logger);
        var notOpen = dbCommand.Connection.State != ConnectionState.Open;
        if (notOpen)
        {
            dbCommand.Connection.Open();
        }

        dbCommand.CommandText = createTableSql;
#if LOGCREATE
            logger.LogDebug($"Create table statement: {createTableSql}");
#endif
        dbCommand.ExecuteNonQuery();
        if (notOpen)
        {
            dbCommand.Connection.Close();
        }
    }

    /// <summary>
    /// Empties the data table.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    public static void EmptyDataTable(this IDbCommand dbCommand, string tableName, string where, params object[] values)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }
        dbCommand.CommandText = $"delete from {tableName.EncloseInIdentifiers()} where {where}";
        dbCommand.PrepareCommandParameters(dbCommand.CommandText, values);
        dbCommand.ExecuteNonQuery();
    }

    /// <summary>
    ///     Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    public static string PrepareCommandParameters(this IDbCommand dbCommand, string commandText, object[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            var dbDataParameter = dbCommand.CreateParameter();
            dbDataParameter.ParameterName = $"{ParameterModel.Instance.ParameterPrefix}Par{index}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
    }
}