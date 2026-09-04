using System;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts;

public class SchemaTableTypes
{
    private readonly DapperContext _dapperContext;
    private readonly string? _connectionStringName;

    public SchemaTableTypes(DapperContext dapperContext)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
    }

    public SchemaTableTypes(DapperContext dapperContext, string connectionStringName)
    {
        _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        _connectionStringName = connectionStringName;
    }

    public SchemaTable[] this[string tableName] =>
        !string.IsNullOrEmpty(_connectionStringName)
            ? _dapperContext.DapperSchema.GetSchemaTable(_connectionStringName, tableName)
            : _dapperContext.DapperSchema.GetSchemaTable(tableName);
}