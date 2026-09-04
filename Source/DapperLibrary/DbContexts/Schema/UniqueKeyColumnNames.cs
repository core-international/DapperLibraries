using System;

namespace DapperLibrary.DbContexts;

public class UniqueKeyColumnNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public UniqueKeyColumnNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public UniqueKeyColumnNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public string[] this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetUniqueKeyColumnNames(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetUniqueKeyColumnNames(tableName);
}
