using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public virtual DbDataReader? GetDataReader(string? commandText, params object?[] values)
    {
        return GetDataReader(commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values)
    {
        return GetDataReaderAsync(commandText, CommandType.Text, values);
    }

    public virtual DbDataReader? GetDataReader(string? commandText, CommandType commandType,
        params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetDataReaderAsync(CommandBehavior.Default, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType,
        params object?[] values)
    {
        return GetDataReaderAsync(CommandBehavior.Default, commandText, commandType, values);
    }

    public virtual DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText,
        params object?[] values)
    {
        return GetDataReader(behavior, commandText, CommandType.Text, values);
    }

    public virtual DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText,
        CommandType commandType, params object?[] values)
    {
        using var blockingCall = BlockingCall.Enter();
        var runAsync = dapperContext.Runner.ExecuteAsync(() =>
            GetDataReaderAsync(behavior, commandText, commandType, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText,
        params object?[] values)
    {
        return GetDataReaderAsync(behavior, commandText, CommandType.Text, values);
    }

    public virtual Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText,
        CommandType commandType, params object?[] values)
    {
        return dapperContext.ConnectionOperations.GetDataReaderAsync(dapperContext.ConnectionStringToRead, behavior, commandText, commandType, values);
    }
}