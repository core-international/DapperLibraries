using System;

namespace DapperLibrary.DbContexts.DefaultConnection;

internal partial interface IDapperInternalSchema
{
    string[] GetViewNames();
    string[] GetProcedureNames();
    string[] GetIndexNames(string? tableName);
    string[] GetViewColumnNames(string? viewName);
    string[] GetIndexColumnNames(string? tableName, string? indexName);
    string[] GetProcedureParameterNames(string? procedureName);
    Type[] GetProcedureParameterTypes(string? procedureName);
}
