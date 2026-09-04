using System.Data.Common;

namespace DapperLibrary;

internal static class DbDataAdapterExtension
{
    public static DbTransaction AddTransactionsToDataAdapter(this DbConnection connection, 
        DbDataAdapter dbDataAdapter)
    {
        var beginTransaction = connection.BeginTransaction();
        return dbDataAdapter.AddTransactionToDataAdapter(beginTransaction);
    }

    public static DbTransaction AddTransactionToDataAdapter(this DbDataAdapter dbDataAdapter, 
        DbTransaction transaction)
    {
        dbDataAdapter.InsertCommand?.Transaction = transaction;

        dbDataAdapter.UpdateCommand?.Transaction = transaction;

        dbDataAdapter.DeleteCommand?.Transaction = transaction;

        return transaction;
    }
}