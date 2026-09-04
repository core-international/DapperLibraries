using System;

namespace DapperLibrary.DbContexts;

/// <summary>
/// The names of the indexes defined on a table: <c>IndexNames["Orders"]</c>.
/// </summary>
public class IndexNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public IndexNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public IndexNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual string[] this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetIndexNames(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetIndexNames(tableName);
}
