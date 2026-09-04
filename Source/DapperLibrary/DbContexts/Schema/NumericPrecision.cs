using System;

namespace DapperLibrary.DbContexts;

public class NumericPrecision
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public NumericPrecision(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public NumericPrecision(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public short this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetNumericPrecision(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetNumericPrecision(tableName, columnName);

    public short this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetNumericPrecision(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetNumericPrecision(tableName, index);
}