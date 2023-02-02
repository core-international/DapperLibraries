using DapperLibrary.DbContexts;

namespace DapperLibrary.Interfaces;

public interface IMergeHelper
{

    int MergeDataTable(params string[] primaryKeys);
}