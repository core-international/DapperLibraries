using System;

namespace DapperLibrary.DbContexts;

public class PrimaryKeyColumnNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public PrimaryKeyColumnNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public PrimaryKeyColumnNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public string[] this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetPrimaryKeyColumnNames(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetPrimaryKeyColumnNames(tableName);
}