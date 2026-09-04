using System;

namespace DapperLibrary.DbContexts;

/// <summary>
/// The column names a view exposes, in view order: <c>ViewColumnNames["vOrders"]</c> - the columns
/// the view declares, not the base-table columns it is built from.
/// </summary>
public class ViewColumnNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ViewColumnNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ViewColumnNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual string[] this[string viewName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetViewColumnNames(_connectionStringName, viewName)
            : _dapperContext.DapperSchema.GetViewColumnNames(viewName);
}
