using System;

namespace DapperLibrary.DbContexts;

public class ColumnSize
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ColumnSize(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ColumnSize(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public int this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnSize(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetColumnSize(tableName, columnName);

    public int this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnSize(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetColumnSize(tableName, index);
}