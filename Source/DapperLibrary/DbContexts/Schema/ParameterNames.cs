using System;

namespace DapperLibrary.DbContexts;

/// <summary>
/// The parameter names of a stored procedure, in declaration order:
/// <c>ParameterNames["spGetOrders"]</c>. Position-aligned with <see cref="ParameterTypes"/>.
/// </summary>
public class ParameterNames
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ParameterNames(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ParameterNames(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual string[] this[string procedureName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetProcedureParameterNames(_connectionStringName, procedureName)
            : _dapperContext.DapperSchema.GetProcedureParameterNames(procedureName);
}
