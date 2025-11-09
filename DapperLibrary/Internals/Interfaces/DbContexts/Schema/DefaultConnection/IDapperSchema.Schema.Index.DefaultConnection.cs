using System;

namespace DapperLibrary.DbContexts.DefaultConnection;

internal partial interface IDapperInternalSchema
{
    bool GetAllowDbNull(string? tableName, int index);
    bool[] GetAllowDbNulls(string? tableName);
    string? GetColumnName(string? tableName, int index);
    int GetColumnOrdinal(string? tableName, int index);
    int GetColumnSize(string? tableName, int index);
    int[] GetColumnSizes(string? tableName);
    Type GetColumnType(string? tableName, int index);
    Type[] GetColumnTypes(string? tableName);
    short GetNumericPrecision(string? tableName, int index);
    short GetNumericScale(string? tableName, int index);
    Enum GetProviderType(string? tableName, int index);
}
