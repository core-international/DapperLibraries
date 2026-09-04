using System;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public string[] GetViewNames()
    {
        return GetViewNames(dapperContext.ConnectionStringToRead);
    }

    public string[] GetProcedureNames()
    {
        return GetProcedureNames(dapperContext.ConnectionStringToRead);
    }

    public string[] GetIndexNames(string? tableName)
    {
        return GetIndexNames(dapperContext.ConnectionStringToRead, tableName);
    }

    public string[] GetViewColumnNames(string? viewName)
    {
        return GetViewColumnNames(dapperContext.ConnectionStringToRead, viewName);
    }

    public string[] GetIndexColumnNames(string? tableName, string? indexName)
    {
        return GetIndexColumnNames(dapperContext.ConnectionStringToRead, tableName, indexName);
    }

    public string[] GetProcedureParameterNames(string? procedureName)
    {
        return GetProcedureParameterNames(dapperContext.ConnectionStringToRead, procedureName);
    }

    public Type[] GetProcedureParameterTypes(string? procedureName)
    {
        return GetProcedureParameterTypes(dapperContext.ConnectionStringToRead, procedureName);
    }
}
