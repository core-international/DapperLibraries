using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Data;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    // Query
    public IEnumerable<T>? Query<T>(string? commandText, params object[] values)
    {
        return Operations.Query<T>(commandText, values);
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, params object[] values)
    {
        return Operations.QueryAsync<T>(commandText, values);
    }

    public T? QueryFirstOrDefault<T>(string? commandText, params object[] values)
    {
        return Operations.QueryFirstOrDefault<T>(commandText, values);
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, params object[] values)
    {
        return Operations.QueryFirstOrDefaultAsync<T>(commandText, values);
    }

    public T? QuerySingle<T>(string? commandText, params object[] values)
    {
        return Operations.QuerySingle<T>(commandText, values);
    }

    public Task<T> QuerySingleAsync<T>(string? commandText, params object[] values)
    {
        return Operations.QuerySingleAsync<T>(commandText, values);
    }

    // Query with CommandType
    public IEnumerable<T>? Query<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.Query<T>(commandText, commandType, values);
    }

    public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, CommandType commandType,
        params object[] values)
    {
        return Operations.QueryAsync<T>(commandText, commandType, values);
    }

    public T? QueryFirstOrDefault<T>(string? commandText, CommandType commandType,
        params object[] values)
    {
        return Operations.QueryFirstOrDefault<T>(commandText, commandType, values);
    }

    public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, CommandType commandType,
        params object[] values)
    {
        return Operations.QueryFirstOrDefaultAsync<T>(commandText, commandType, values);
    }

    public T? QuerySingle<T>(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.QuerySingle<T>(commandText, commandType, values);
    }

    public Task<T?> QuerySingleAsync<T>(string? commandText, CommandType commandType,
        params object[] values)
    {
        return Operations.QuerySingleAsync<T>(commandText, commandType, values);
    }

    // QueryMultiple
    public SqlMapper.GridReader? QueryMultiple(string? commandText, params object[] values)
    {
        return Operations.QueryMultiple(commandText, values);
    }

    public Task<SqlMapper.GridReader> QueryMultipleAsync(string? commandText, params object[] values)
    {
        return Operations.QueryMultipleAsync(commandText, values);
    }

    // GetDataTable
    public DataTable? GetDataTable(string? commandText, params object?[] values)
    {
        return Operations.GetDataTable(commandText, values);
    }

    public Task<DataTable?> GetDataTableAsync(string? commandText, params object?[] values)
    {
        return Operations.GetDataTableAsync(commandText, values);
    }

    public DataTable? GetDataTable(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.GetDataTable(commandText, commandType, values);
    }

    public Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.GetDataTableAsync(commandText, commandType, values);
    }

    // GetDataSet
    public DataSet? GetDataSet(string? commandText, params object?[]? values)
    {
        return Operations.GetDataSet(commandText, values);
    }

    public Task<DataSet?> GetDataSetAsync(string? commandText, params object?[] values)
    {
        return Operations.GetDataSetAsync(commandText, values);
    }

    public DataSet? GetDataSet(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.GetDataSet(commandText, commandType, values);
    }

    public Task<DataSet?> GetDataSetAsync(string? commandText, CommandType commandType, params object[] values)
    {
        return Operations.GetDataSetAsync(commandText, commandType, values);
    }

    // GetDataReader
    public DbDataReader? GetDataReader(string? commandText, params object?[] values)
    {
        return Operations.GetDataReader(commandText, values);
    }

    public Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values)
    {
        return Operations.GetDataReaderAsync(commandText, values);
    }

    public DbDataReader? GetDataReader(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.GetDataReader(commandText, commandType, values);
    }

    public Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.GetDataReaderAsync(commandText, commandType, values);
    }

    // GetScalar
    public T? GetScalar<T>(string? commandText, params object?[] values)
    {
        return Operations.GetScalar<T>(commandText, values);
    }

    public Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values)
    {
        return Operations.GetScalarAsync<T>(commandText, values);
    }

    public T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.GetScalar<T>(commandText, commandType, values);
    }

    public Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.GetScalarAsync<T>(commandText, commandType, values);
    }

    // Delete
    public int Delete<T>(T value, string? tableName = null)
    {
        return Operations.Delete(value, tableName);
    }

    public Task<int> DeleteAsync<T>(T value, string? tableName = null)
    {
        return Operations.DeleteAsync(value, tableName);
    }

    public DataColumnCollection? GetTableColumnsFromDb(DataTable? dataTable)
    {
        return Operations.GetTableColumnsFromDb(dataTable);
    }

    public Task<DataColumnCollection?> GetTableColumnsFromDbAsync(DataTable? dataTable)
    {
        return Operations.GetTableColumnsFromDbAsync(dataTable);
    }

    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Operations.DeleteEnumerable(values, tableName);
    }

    public Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Operations.DeleteEnumerableAsync(values, tableName);
    }

    // Save
    public int Save<T>(T value, string? tableName = null)
    {
        return Operations.Save(value, tableName);
    }

    public Task<int> SaveAsync<T>(T value, string? tableName = null)
    {
        return Operations.SaveAsync(value, tableName);
    }

    // Save Enumerable
    public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Operations.SaveEnumerable(values, tableName);
    }

    public Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return Operations.SaveEnumerableAsync(values, tableName);
    }

    public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters,
        string? tableName = null)
    {
        return Operations.SaveEnumerableUsingCommandText(values, commandText, parameters, tableName);
    }

    public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText,
        object? parameters, string? tableName = null)
    {
        return Operations.SaveEnumerableUsingCommandTextAsync(values, commandText, parameters, tableName);
    }

    // SaveDataTable
    public int SaveDataTable(DataTable? dataTable, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return Operations.SaveDataTable(dataTable, logSavedRows, conflictOption, rowUpdatedHandler);
    }

    public int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable,
        bool addDateSuffix = false)
    {
        return Operations.SaveDataTable(table, rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
    }

    public Task<int> SaveDataTableAsync(DataTable? dataTable, bool logSavedRows = false,
        ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        return Operations.SaveDataTableAsync(dataTable, logSavedRows, conflictOption, rowUpdatedHandler);
    }

    public Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        bool emptyTable, bool addDateSuffix = false)
    {
        return Operations.SaveDataTableAsync(table, rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
    }

    // SetData
    public int SetData(string? commandText, params object?[] values)
    {
        return Operations.SetData(commandText, values);
    }

    public Task<int> SetDataAsync(string? commandText, params object?[] values)
    {
        return Operations.SetDataAsync(commandText, values);
    }

    public int SetData(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.SetData(commandText, commandType, values);
    }

    public Task<int> SetDataAsync(string? commandText, CommandType commandType, params object?[] values)
    {
        return Operations.SetDataAsync(commandText, commandType, values);
    }
}