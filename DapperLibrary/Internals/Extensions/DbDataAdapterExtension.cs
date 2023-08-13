using System.Data.Common;

namespace DapperLibrary;

internal static class DbDataAdapterExtension
{
    public static DbTransaction AddTransactionsToDataAdapter(this DbConnection connection, DbDataAdapter dbDataAdapter)
    {
        var beginTransaction = connection.BeginTransaction();
        if (dbDataAdapter.InsertCommand != null)
        {
            dbDataAdapter.InsertCommand.Transaction = beginTransaction;
        }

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