using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public int SaveUsingCommandText<T>(T value, string commandText, object parameters, 
        string? tableName = null)
    {
        var returnValue = parent.EnumerableContext.GetEnumerableReturnValue<T>(
            "SaveEnumerableUsingCommandText", value, commandText, parameters, tableName, 
            parent.DatabaseModel.Logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return SaveEnumerableUsingCommandText(new[] { value }, commandText, parameters, tableName);
    }

    public async Task<int> SaveUsingCommandTextAsync<T>(T value, string commandText, object? parameters,
        string? tableName = null)
    {
        var returnValue = await parent.EnumerableContext.GetEnumerableReturnValueAsync<T>(
            "SaveEnumerableUsingCommandTextAsync", value, commandText, parameters, tableName, 
            parent.DatabaseModel.Logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return await SaveEnumerableUsingCommandTextAsync(new[] { value }, commandText, parameters, tableName);
    }

    public int SaveUsingCommandTextAndConnection<T>(string connectionStringName, T value, string commandText,
        object parameters, string? tableName = null)
    {
        var returnValue = parent.EnumerableContext.GetEnumerableReturnValue<T>(
            "SaveEnumerableUsingCommandTextWithConnection", connectionStringName, value, 
            commandText, parameters, tableName, parent.DatabaseModel.Logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return SaveEnumerableUsingCommandText(connectionStringName, new[] { value }, 
            commandText, parameters, tableName);
    }

    public async Task<int> SaveUsingCommandTextAndConnectionAsync<T>(string connectionStringName, T value,
        string commandText, object parameters, string? tableName = null)
    {
        var returnValue = await parent.EnumerableContext.GetEnumerableReturnValueAsync<T>(
            "SaveEnumerableUsingCommandTextWithConnectionAsync", 
            connectionStringName, value, commandText, parameters, tableName, parent.DatabaseModel.Logger);
        if (returnValue != null)
        {
            return returnValue.Value;
        }
        return await SaveEnumerableUsingCommandTextAsync(connectionStringName, 
            new[] { value }, commandText, parameters, tableName);
    }
}