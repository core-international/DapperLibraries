using System;

namespace DapperLibrary.DbContexts.DefaultConnection;

internal partial interface IDapperInternalSchema
{
    bool GetAllowDbNull(string? tableName, string columnName);
    int GetColumnOrdinal(string? tableName, string? columnName);
    int GetColumnSize(string? tableName, string columnName);
    Type GetColumnType(string? tableName, string columnName);
    short GetNumericPrecision(string? tableName, string columnName);
    short GetNumericScale(string? tableName, string columnName);
    Enum GetProviderType(string? tableName, string columnName);
}
