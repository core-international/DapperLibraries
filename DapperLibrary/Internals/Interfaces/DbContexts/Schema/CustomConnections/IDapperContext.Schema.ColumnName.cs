using System;

namespace DapperLibrary.DbContexts.CustomConnections;

internal partial interface ICustomConnectionSchema
{
    bool GetAllowDbNull(string connectionStringName, string? tableName, string columnName);
    int GetColumnOrdinal(string connectionStringName, string? tableName, string? columnName);
    int GetColumnSize(string connectionStringName, string? tableName, string columnName);
    Type GetColumnType(string connectionStringName, string? tableName, string columnName);
    short GetNumericPrecision(string connectionStringName, string? tableName, string columnName);
    short GetNumericScale(string connectionStringName, string? tableName, string columnName);
    Enum GetProviderType(string connectionStringName, string? tableName, string columnName);
}
