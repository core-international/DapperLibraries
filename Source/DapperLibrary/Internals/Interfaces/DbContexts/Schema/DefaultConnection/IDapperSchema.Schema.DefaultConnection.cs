using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts.DefaultConnection;

internal partial interface IDapperInternalSchema
{
    string[] GetColumnNames(string? tableName);
    int GetIdentityColumnIndex(string? tableName);
    string? GetIdentityColumn(string? tableName);
    string[] GetPrimaryKeyColumnNames(string? tableName);
    SchemaTable[] GetSchemaTable(string? tableName);
    string[] GetTableNames();
    string[] GetUniqueKeyColumnNames(string? tableName);
}
