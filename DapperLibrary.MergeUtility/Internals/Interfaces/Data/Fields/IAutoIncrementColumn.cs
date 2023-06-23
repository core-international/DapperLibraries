namespace DapperLibrary.Internals.Interfaces.Data.Fields;

internal interface IAutoIncrementColumn : IFieldIndexer<bool>
{
    new bool this[string fieldName] { get; set; }

    new bool this[int fieldName] { get; set; }

    string[] GetFieldNames();
}