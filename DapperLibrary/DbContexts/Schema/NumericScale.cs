using System;

namespace DapperLibrary.DbContexts;

public class NumericScale
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public NumericScale(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public NumericScale(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public short this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetNumericScale(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetNumericScale(tableName, columnName);

    public short this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetNumericScale(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetNumericScale(tableName, index);
}