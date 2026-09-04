using System;

namespace DapperLibrary.DbContexts.CustomConnections;

internal partial interface ICustomConnectionSchema
{
    string[] GetViewNames(string connectionStringName);
    string[] GetProcedureNames(string connectionStringName);
    string[] GetIndexNames(string connectionStringName, string? tableName);
    string[] GetViewColumnNames(string connectionStringName, string? viewName);
    string[] GetIndexColumnNames(string connectionStringName, string? tableName, string? indexName);
    string[] GetProcedureParameterNames(string connectionStringName, string? procedureName);
    Type[] GetProcedureParameterTypes(string connectionStringName, string? procedureName);
}
