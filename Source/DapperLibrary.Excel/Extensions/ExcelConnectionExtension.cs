using System;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Excel.DbContexts;
using DapperLibrary.Factory;
using Isam.Data.IsamClient;

namespace DapperLibrary.Excel;

/// <summary>
/// Turns a live IsamConnection over a workbook into an ExcelDapperContext that works through it.
/// </summary>
public static class ExcelConnectionExtension
{
    /// <summary>
    /// Builds an ExcelDapperContext bound to <paramref name="connection" />, and enlists that connection in the
    /// context's managed connections so every operation runs through it instead of opening the workbook twice.
    /// </summary>
    /// <remarks>
    /// Deliberately not named <c>ToDapperContext</c>: that name already extends <see cref="IsamConnection" />
    /// for the ISAM package, and two extension methods of one name over one receiver would be ambiguous
    /// wherever both namespaces are imported.
    /// </remarks>
    /// <param name="connection">The connection to work through. It may be open or closed; the
    /// operations open it on demand.</param>
    /// <param name="ownsConnection">Whether disposing the returned context should close and dispose
    /// the connection. Defaults to false: the caller created the connection and keeps using it.</param>
    public static ExcelDapperContext ToExcelDapperContext(this IsamConnection connection, bool ownsConnection = false)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var context = new ExcelDapperContext(new DapperConnectionStringSettings(
            DapperContextFactory.Instance.DefaultConnectionStringToRead,
            connection.ConnectionString,
            typeof(IsamConnection).Namespace));
        context.EnlistConnection(connection, ownsConnection);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }
}
