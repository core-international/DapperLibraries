using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Model;

internal class TableMetaData : ITableMetadata
{
    public TableMetaData(string[] fieldNames, string[] primaryKeys)
    {
        FieldNames = fieldNames;
        PrimaryKeys = primaryKeys;
    }

    public string[] FieldNames { get; set; }
    public string[] PrimaryKeys { get; set; }
}