using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.Data;
using DapperLibrary.DbContexts.Schemas;

namespace DapperLibrary.DbContexts;

internal class CustomConnection : ICustomConnection
{
    public string ConnectionStringName { get; }
    public DapperContext Context { get; }

    public CustomConnection(string connectionStringName, DapperContext dapperContext)
    {
        this.ConnectionStringName = connectionStringName;
        this.Context = dapperContext;
        Schema = new DatabaseSchema(dapperContext, connectionStringName);
    }

    public DataColumnCollection? GetTableColumnsFromDb(DataTable? dataTable)
    {
        return Context.ConnectionOperations.GetTableColumnsFromDb(ConnectionStringName, dataTable);
    }

    public Task<DataColumnCollection?> GetTableColumnsFromDbAsync(DataTable? dataTable)
    {
        return Context.ConnectionOperations.GetTableColumnsFromDbAsync(ConnectionStringName, dataTable);
    }

    public DataTable? GetDataTable(string? commandText, params object?[] values)
    {
        return Context.ConnectionOperations.GetDataTable(ConnectionStringName, commandText, null, values);
    }

    public Task<DataTable?> GetDataTableAsync(string? commandText, params object?[] values)
    {
        return Context.ConnectionOperations.GetDataTableAsync(ConnectionStringName, commandText, values);
    }

    public DataTable? GetDataTable(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.GetDataTable(ConnectionStringName, commandText, commandType, values);
    }

    public Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.GetDataTableAsync(ConnectionStringName, commandText, commandType, values);
    }

    public DataSet? GetDataSet(string? commandText, params object?[]? values)
    {
        return Context.ConnectionOperations.GetDataSet(ConnectionStringName, commandText, null, values);
    }

    public Task<DataSet?> GetDataSetAsync(string? commandText, params object?[] values)
    {
        return Context.ConnectionOperations.GetDataSetAsync(ConnectionStringName, commandText, values);
    }

    public DataSet? GetDataSet(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.GetDataSet(ConnectionStringName, commandText, commandType, values);
    }

    public Task<DataSet?> GetDataSetAsync(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.GetDataSetAsync(ConnectionStringName, commandText, commandType, values);
    }

    public SqlMapper.GridReader? QueryMultiple(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QueryMultiple(ConnectionStringName, commandText, values);
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QueryMultipleAsync(ConnectionStringName, commandText, values);
    }

    public int SetData(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.SetData(ConnectionStringName, commandText, vals);
    }

    public Task<int> SetDataAsync(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.SetDataAsync(ConnectionStringName, commandText, vals);
    }

    public int SetData(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.SetData(ConnectionStringName, commandText, commandType, vals);
    }

    public Task<int> SetDataAsync(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.SetDataAsync(ConnectionStringName, commandText, commandType, vals);
    }

    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Context.ConnectionOperations.SaveEnumerable(ConnectionStringName, values, tableName);
    }

    public Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Context.ConnectionOperations.SaveEnumerableAsync(ConnectionStringName, values, tableName);
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null)
    {
        return Context.ConnectionOperations.SaveEnumerableUsingCommandText(ConnectionStringName, values, commandText, parameters, tableName);
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null)
    {
        return Context.ConnectionOperations.SaveEnumerableUsingCommandTextAsync(ConnectionStringName, values, commandText, parameters, tableName);
    }

    public int Save<T>(T value, string? tableName = null)
    {
        return Context.ConnectionOperations.Save(ConnectionStringName, value, tableName);
    }

    public Task<int> SaveAsync<T>(T value, string? tableName = null)
    {
        return Context.ConnectionOperations.SaveAsync(ConnectionStringName, value, tableName);
    }

    public int SaveDataTable(DataTable? dataTable, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues, EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return Context.ConnectionOperations.SaveDataTable(ConnectionStringName, dataTable, logSavedRows, conflictOption, rowUpdatedHandler);
    }

    public int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        return Context.ConnectionOperations.SaveDataTable(ConnectionStringName, table, rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
    }

    public Task<int> SaveDataTableAsync(DataTable? dataTable, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues, EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return Context.ConnectionOperations.SaveDataTableAsync(ConnectionStringName, dataTable, logSavedRows, conflictOption, rowUpdatedHandler);
    }

    public Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        return Context.ConnectionOperations.SaveDataTableAsync(ConnectionStringName, table, rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
    }

    public IEnumerable<T>? Query<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QueryAndCommandType<T>(ConnectionStringName, commandText, commandType, values);
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QueryAndCommandTypeAsync<T>(ConnectionStringName, commandText, commandType, values);
    }

    public T? QueryFirstOrDefault<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QueryFirstOrDefaultAndCommandType<T>(ConnectionStringName, commandText, commandType, values);
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QueryFirstOrDefaultAndCommandTypeAsync<T>(ConnectionStringName, commandText, commandType, values);
    }

    public T? QuerySingle<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QuerySingleAndCommandType<T>(ConnectionStringName, commandText, commandType, values);
    }

    public Task<T?> QuerySingleAsync<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Context.ConnectionOperations.QuerySingleAndCommandTypeAsync<T>(ConnectionStringName, commandText, commandType, values);
    }

    public T? GetScalar<T>(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetScalar<T>(ConnectionStringName, commandText, vals);
    }

    public Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetScalarAsync<T>(ConnectionStringName, commandText, vals);
    }

    public T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetScalar<T>(ConnectionStringName, commandText, commandType, vals);
    }

    public Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetScalarAsync<T>(ConnectionStringName, commandText, commandType, vals);
    }

    public IEnumerable<T>? Query<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.Query<T>(ConnectionStringName, commandText, values);
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QueryAsync<T>(ConnectionStringName, commandText, values);
    }

    public T? QueryFirstOrDefault<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QueryFirstOrDefault<T>(ConnectionStringName, commandText, values);
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QueryFirstOrDefaultAsync<T>(ConnectionStringName, commandText, values);
    }

    public T? QuerySingle<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QuerySingle<T>(ConnectionStringName, commandText, values);
    }

    public Task<T> QuerySingleAsync<T>(string? commandText, params object[] values)
    {
        return Context.ConnectionOperations.QuerySingleAsync<T>(ConnectionStringName, commandText, values);
    }

    public DbDataReader? GetDataReader(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetDataReader(ConnectionStringName, commandText, vals);
    }

    public Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetDataReaderAsync(ConnectionStringName, commandText, vals);
    }

    public DbDataReader? GetDataReader(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetDataReader(ConnectionStringName, Context.Behavior.CommandBehavior, commandText, commandType, vals);
    }

    public Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType, params object?[] values)
    {
        var vals = values ?? new object[0];
        return Context.ConnectionOperations.GetDataReaderAsync(ConnectionStringName, Context.Behavior.CommandBehavior, commandText, commandType, vals);
    }

    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Context.ConnectionOperations.DeleteEnumerable(ConnectionStringName, values, tableName);
    }

    public Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Context.ConnectionOperations.DeleteEnumerableAsync(ConnectionStringName, values, tableName);
    }

    public int Delete<T>(T value, string? tableName = null)
    {
        return Context.ConnectionOperations.Delete(ConnectionStringName, value, tableName);
    }

    public Task<int> DeleteAsync<T>(T value, string? tableName = null)
    {
        return Context.ConnectionOperations.DeleteAsync(ConnectionStringName, value, tableName);
    }

    public ISchema Schema { get; }
}