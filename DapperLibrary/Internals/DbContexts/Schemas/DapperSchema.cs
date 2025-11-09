using System.Data;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts.CustomConnections;
using DapperLibrary.DbContexts.DefaultConnection;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema: IDapperInternalSchema, ICustomConnectionSchema
{
    private readonly DapperContext dapperContext;

    public DapperSchema(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
    }

    public virtual DataTable GetSchemaTable(string? tableName, out string cacheKey)
    {
        var connectionStringName = dapperContext.ConnectionStringToRead;
        return GetSchemaTable(connectionStringName, tableName, out cacheKey);
    }

    protected internal virtual DataTable GetSchemaTable(string connectionStringName, string? tableName, out string cacheKey)
    {
        cacheKey = $"select * from {dapperContext.DatabaseModel.EncloseInIdentifiers(tableName)} where 0=1";
        var commandText = cacheKey;
        var dataTable = CacheUtility.Instance.GetValueFromCache($"{connectionStringName}|{cacheKey}", () =>
        {
            using var dataReader = dapperContext.ConnectionOperations.GetDataReader(connectionStringName, 
                CommandBehavior.KeyInfo | CommandBehavior.SchemaOnly, commandText, CommandType.Text);
            return dataReader?.GetSchemaTable();
        })!;
        return dataTable;
    }

}