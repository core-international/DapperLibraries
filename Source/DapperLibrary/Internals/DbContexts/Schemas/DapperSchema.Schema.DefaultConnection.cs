using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public string[] GetColumnNames(string? tableName)
    {
        return GetColumnNames(dapperContext.ConnectionStringToRead, tableName);
    }

    public int GetIdentityColumnIndex(string? tableName)
    {
        return GetIdentityColumnIndex(dapperContext.ConnectionStringToRead, tableName);
    }

    public string? GetIdentityColumn(string? tableName)
    {
        return GetIdentityColumn(dapperContext.ConnectionStringToRead, tableName);
    }

    public string[] GetPrimaryKeyColumnNames(string? tableName)
    {
        return GetPrimaryKeyColumnNames(dapperContext.ConnectionStringToRead, tableName);
    }

    public SchemaTable[] GetSchemaTable(string? tableName)
    {
        return GetSchemaTable(dapperContext.ConnectionStringToRead, tableName);
    }

    public string[] GetTableNames()
    {
        return GetTableNames(dapperContext.ConnectionStringToRead);
    }

    public string[] GetUniqueKeyColumnNames(string? tableName)
    {
        return GetUniqueKeyColumnNames(dapperContext.ConnectionStringToRead, tableName);
    }

}
