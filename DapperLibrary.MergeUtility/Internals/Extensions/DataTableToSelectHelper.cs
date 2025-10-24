#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.Helpers;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.Data;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions;

internal static class DataTableToSelectHelper
{
    public static string DataTableToSelect(this IDapperContext database, ITableMetadata? schemaFromSelect, string firstPart,
        string? tableName, string? e, string tableToSelect)
    {
        return
            $@"{firstPart} FROM {database.EncloseInIdentifiers(tableName)} a LEFT JOIN ({tableToSelect} {e ?? string.Empty}) b 
                        ON {JoinWhereHelper.CreateJoin(database, schemaFromSelect)} WHERE {JoinWhereHelper.CreateWhere(database, schemaFromSelect)}";
    }

    public static string TableToSelect(IDapperContext database, ref ITableMetadata[]? schemaFromSelect,
        IToSelectUtility toSelectUtility, DataTable? dataTable, string? tableName, bool useParameters, out object[]? values)
    {
        values = null;
        schemaFromSelect ??= new ITableMetadata[]
        {
            new TableMetaData(database.GetColumnNames(tableName).ToArray(),
                database.GetPrimaryKeyColumnNames(tableName).ToArray())
        };

        var tableToSelect = useParameters
            ? toSelectUtility.ToSelect(database, out values, database.GetPrimaryKeyColumnNames(tableName).ToArray())
            : toSelectUtility.ToSelect(database, true, true, database.GetPrimaryKeyColumnNames(tableName).ToArray());
        return tableToSelect;
    }
}