namespace DapperLibrary;

public interface IMergeHelper
{
    int Merge();
    int MergeDataTable(params string[]? primaryKeys);
}