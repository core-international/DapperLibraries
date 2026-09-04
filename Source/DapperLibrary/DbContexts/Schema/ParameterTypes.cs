using System;

namespace DapperLibrary.DbContexts;

/// <summary>
/// The CLR types of a stored procedure's parameters, in declaration order:
/// <c>ParameterTypes["spGetOrders"]</c>. Position-aligned with <see cref="ParameterNames"/>. A
/// parameter whose database type the provider's model does not describe comes back as
/// <see cref="object"/> rather than throwing.
/// </summary>
public class ParameterTypes
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public ParameterTypes(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public ParameterTypes(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public virtual Type[] this[string procedureName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetProcedureParameterTypes(_connectionStringName, procedureName)
            : _dapperContext.DapperSchema.GetProcedureParameterTypes(procedureName);
}
