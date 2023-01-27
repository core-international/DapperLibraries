using System.Data.Common;

namespace DapperLibrary.Extensions.Data.Access;

/// <summary>
///     DbDataAdapterExtension class.
/// </summary>
public static class DbDataAdapterExtension
{
    /// <summary>
    ///     Adds the transactions to data adapter.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="dbDataAdapter">The database data adapter.</param>
    /// <returns>DbTransaction.</returns>
    public static DbTransaction AddTransactionsToDataAdapter(this DbConnection connection, DbDataAdapter dbDataAdapter)
    {
        var beginTransaction = connection.BeginTransaction();
        dbDataAdapter.InsertCommand.Transaction = beginTransaction;
        if (dbDataAdapter.UpdateCommand != null)
        {
            dbDataAdapter.UpdateCommand.Transaction = beginTransaction;
        }

        if (dbDataAdapter.DeleteCommand != null)
        {
            dbDataAdapter.DeleteCommand.Transaction = beginTransaction;
        }

        return beginTransaction;
    }
}