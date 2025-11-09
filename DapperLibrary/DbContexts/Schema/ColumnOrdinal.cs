using System;

namespace DapperLibrary.DbContexts;

public class ColumnOrdinal
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ColumnOrdinal(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ColumnOrdinal(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public int this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnOrdinal(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetColumnOrdinal(tableName, columnName);

    public int this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnOrdinal(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetColumnOrdinal(tableName, index);
}