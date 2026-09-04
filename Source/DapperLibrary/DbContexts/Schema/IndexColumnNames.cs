using System;

namespace DapperLibrary.DbContexts;

/// <summary>
/// The column names an index is built on, in index order: <c>IndexColumnNames["IX_Orders_Date"]</c>.
/// Index names are only unique per table on MySQL and SQLite, so the two-argument form
/// <c>IndexColumnNames["Orders", "IX_Date"]</c> is there to disambiguate; the one-argument form
/// answers for the first index carrying that name.
/// </summary>
public class IndexColumnNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public IndexColumnNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public IndexColumnNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual string[] this[string indexName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetIndexColumnNames(_connectionStringName, null, indexName)
            : _dapperContext.DapperSchema.GetIndexColumnNames(null, indexName);

    public virtual string[] this[string tableName, string indexName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetIndexColumnNames(_connectionStringName, tableName, indexName)
            : _dapperContext.DapperSchema.GetIndexColumnNames(tableName, indexName);
}
