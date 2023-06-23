using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Internals.Data.Helpers;
using DapperLibrary.Internals.Data.ToSelectUtility;
using DapperLibrary.Internals.Interfaces.Data;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Extensions;

internal static class DataTableToSelectHelper
{
    public static string DataTableToSelect(this DapperContext database, ITableMetadata schemaFromSelect, string firstPart,
        string tableName, string @where, string tableToSelect)
    {
        return
            $@"{firstPart} FROM {database.EncloseInIdentifiers(tableName)} a LEFT JOIN ({tableToSelect} {@where ?? string.Empty}) b 
                        ON {JoinWhereHelper.CreateJoin(database, schemaFromSelect)} WHERE {JoinWhereHelper.CreateWhere(database, schemaFromSelect)}";
    }

    public static string TableToSelect(DapperContext database, ref ITableMetadata[] schemaFromSelect,
        IToSelectUtility toSelectUtility, DataTable dataTable, string tableName, bool useParameters, out object[] values)
    {
        values = null;
        schemaFromSelect ??= new ITableMetadata[]
        {
            new TableMetaData(database.GetColumnNames(tableName).ToArray(),
                database.GetPrimaryKeyColumnNames(tableName).ToArray())
        };

        toSelectUtility ??= DataTableToSelectUtility.GetInstance(dataTable);

        var tableToSelect = useParameters
            ? toSelectUtility.ToSelect(database, out values, database.GetPrimaryKeyColumnNames(tableName).ToArray())
            : toSelectUtility.ToSelect(database, true, true, database.GetPrimaryKeyColumnNames(tableName).ToArray());
        return tableToSelect;
    }
}