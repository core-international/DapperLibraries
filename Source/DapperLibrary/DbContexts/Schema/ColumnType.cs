using System;

namespace DapperLibrary.DbContexts;

public class ColumnType
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ColumnType(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ColumnType(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public Type this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnType(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetColumnType(tableName, columnName);

    public Type this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnType(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetColumnType(tableName, index);
}