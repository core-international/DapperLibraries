using System.Collections.Generic;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Internals.Interfaces.MergeUtility;

internal interface IMergeHelperBase
{
    void AddEventHandlers(DapperContext database);

    int Merge(params KeyValuePair<string, object>[] otherFieldValues);

    bool UseCreateTableFromSelect { get; set; }

    string GeneratedSql { get; }

}