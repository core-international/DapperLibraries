using System.Data;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data;

/// <summary>
/// LoadExtension class.
/// </summary>
public static class LoadExtension
{
    /// <summary>
    ///     Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, string where)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        dbConnection.Open();
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(where);
        var reader = dbCommand.ExecuteReader();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        dbConnection.Close();
        return table;
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context, string connectionStringName, string tableName)
    {
        return LoadTableWithConnection(context, connectionStringName, tableName, false, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context, string connectionStringName, string tableName,
        bool asInserted)
    {
        return LoadTableWithConnection(context, connectionStringName, tableName, asInserted, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context, string connectionStringName, string tableName,
        string where)
    {
        return context.LoadTableWithConnection(connectionStringName, tableName, false, where);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context,
        string connectionStringName,
        string tableName,
        bool asInserted, string where)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        dbConnection.Open();

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(tableName, where);

        var reader = dbConnection.ExecuteReader(tableColumnsFromDb, CommandBehavior.CloseConnection);

        var dataTable = new DataTable(tableName);
        if (asInserted)
        {
            dataTable.LoadTableAsInsert(reader);
        }
        else
        {
            dataTable.LoadTable(reader);
        }

        dbConnection.Close();
        return dataTable;
    }

    /// <summary>
    ///     Loads the table as inserted.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableAsInsertedWithConnection(this DapperContext context, string connectionStringName,
        string tableName, string where = "1=1")
    {
        return LoadTableWithConnection(context, connectionStringName, tableName, true, where);
    }

    /// <summary>
    ///     Loads the table from select.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="select">The select.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableFromSelectWithConnection(this DapperContext context, string connectionStringName, string select,
        params object[] values)
    {
        var dataReader = context.GetDataReaderWithConnection(connectionStringName, select, values);
        var table = new DataTable();
        table.Load(dataReader);
        dataReader.Close();
        return table;
    }
}