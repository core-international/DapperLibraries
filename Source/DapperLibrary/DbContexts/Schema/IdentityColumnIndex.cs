using System;

namespace DapperLibrary.DbContexts;

public class IdentityColumnIndex
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public IdentityColumnIndex(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public IdentityColumnIndex(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public int this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetIdentityColumnIndex(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetIdentityColumnIndex(tableName);
}