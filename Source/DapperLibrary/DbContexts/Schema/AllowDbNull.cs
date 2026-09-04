using System;

namespace DapperLibrary.DbContexts;

public class AllowDbNull
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public AllowDbNull(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public AllowDbNull(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public bool this[string tableName, string columnName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetAllowDbNull(_connectionStringName, tableName, columnName)
            : _dapperContext.DapperSchema.GetAllowDbNull(tableName, columnName);

    public bool this[string tableName, int index] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetAllowDbNull(_connectionStringName, tableName, index)
            : _dapperContext.DapperSchema.GetAllowDbNull(tableName, index);
}