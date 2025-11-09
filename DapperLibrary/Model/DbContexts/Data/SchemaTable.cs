using System;

namespace DapperLibrary.DbContexts.Data;

public class SchemaTable
{
    internal SchemaTable(string columnName, int columnOrdinal, int columnSize, int numericPrecision, 
        int numericScale, Type? dataType, string providerType, bool isLong, bool allowDbNull, 
        bool isReadOnly, bool isRowVersion, bool isUnique, bool isKey, bool isAutoIncrement, 
        string baseSchemaName, string baseCatalogName, string baseTableName, string baseColumnName)
    {
        ColumnName = columnName;
        ColumnOrdinal = columnOrdinal;
        ColumnSize = columnSize;
        NumericPrecision = numericPrecision;
        NumericScale = numericScale;
        DataType = dataType;
        ProviderType = providerType;
        IsLong = isLong;
        AllowDbNull = allowDbNull;
        IsReadOnly = isReadOnly;
        IsRowVersion = isRowVersion;
        IsUnique = isUnique;
        IsKey = isKey;
        IsAutoIncrement = isAutoIncrement;
        BaseSchemaName = baseSchemaName;
        BaseCatalogName = baseCatalogName;
        BaseTableName = baseTableName;
        BaseColumnName = baseColumnName;
    }

    public string ColumnName { get; }
    public int ColumnOrdinal { get; }
    public int ColumnSize { get; }
    public int NumericPrecision { get; }
    public int NumericScale { get; }
    public Type? DataType { get; }
    public string ProviderType { get; }
    public bool IsLong { get; }
    public bool AllowDbNull { get; }
    public bool IsReadOnly { get; }
    public bool IsRowVersion { get; }
    public bool IsUnique { get; }
    public bool IsKey { get; }
    public bool IsAutoIncrement { get; }
    public string BaseSchemaName { get; }
    public string BaseCatalogName { get; }
    public string BaseTableName { get; }
    public string BaseColumnName { get; }
}