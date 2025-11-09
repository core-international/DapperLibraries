using System;

namespace DapperLibrary.DbContexts;

public class ColumnNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ColumnNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ColumnNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual string[] this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetColumnNames(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetColumnNames(tableName);
}