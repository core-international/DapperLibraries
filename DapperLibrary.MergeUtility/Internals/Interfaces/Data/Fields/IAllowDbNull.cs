namespace DapperLibrary.Interfaces.Data.Fields;

internal interface IAllowDbNull : IFieldIndexer<bool>
{
    string[] GetFieldNames();
}