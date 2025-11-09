using System;

namespace DapperLibrary.DbContexts;

public class IdentityColumn
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public IdentityColumn(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public IdentityColumn(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public string? this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetIdentityColumn(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetIdentityColumn(tableName);
}