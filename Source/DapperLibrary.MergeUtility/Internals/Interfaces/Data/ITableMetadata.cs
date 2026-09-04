namespace DapperLibrary.Interfaces.Data;

internal interface ITableMetadata
{

    string[] FieldNames { get; }

    string[] PrimaryKeys { get; set; }
}