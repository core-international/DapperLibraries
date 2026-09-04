using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts.CustomConnections;

internal partial interface ICustomConnectionSchema
{
    string[] GetColumnNames(string connectionStringName, string? tableName);
    int GetIdentityColumnIndex(string connectionStringName, string? tableName);
    string? GetIdentityColumn(string? tableName, string connectionStringName);
    string[] GetPrimaryKeyColumnNames(string connectionStringName, string? tableName);
    SchemaTable[] GetSchemaTable(string connectionStringName, string? tableName);
    string[] GetTableNames(string connectionStringName);
    string[] GetUniqueKeyColumnNames(string connectionStringName, string? tableName);
}
