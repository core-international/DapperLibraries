using System;

namespace DapperLibrary.DbContexts.CustomConnections;

internal partial interface ICustomConnectionSchema
{
    bool GetAllowDbNull(string connectionStringName, string? tableName, int index);
    bool[] GetAllowDbNulls(string connectionStringName, string? tableName);
    string? GetColumnName(string connectionStringName, string? tableName, int index);
    int GetColumnOrdinal(string connectionStringName, string? tableName, int index);
    int GetColumnSize(string connectionStringName, string? tableName, int index);
    int[] GetColumnSizes(string connectionStringName, string? tableName);
    Type GetColumnType(string connectionStringName, string? tableName, int index);
    Type[] GetColumnTypes(string connectionStringName, string? tableName);
    short GetNumericPrecision(string connectionStringName, string? tableName, int index);
    short GetNumericScale(string connectionStringName, string? tableName, int index);
    Enum GetProviderType(string connectionStringName, string? tableName, int index);
}
