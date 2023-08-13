using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.BaseTypes;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.Data.Context;

public static class DictionariesToTableExtender
{
    public static Dictionary<string, DataTable?> ToDatabaseTables(this IDapperContext dapperContext,
        Dictionary<string, Dictionary<string, string>> dictionary)
    {
        var dataTables = new Dictionary<string, DataTable?>();
        foreach (var key in dictionary.Keys)
        {
            var keyValueModels = dictionary[key].Select(i => new KeyValueModel(i.Key, i.Value));
            var table=ToDatabaseTable(dapperContext, keyValueModels, key);
            dataTables.Add(key, table);
        }

        return dataTables;
    }

    public static DataTable? ToDatabaseTable(this IDapperContext dapperContext, IEnumerable<KeyValueModel> keyValueModels, string tableName)
    {
        var table = keyValueModels.ToDataTable();
        table.TableName = tableName;
        table.Columns["Key"].MaxLength = 50;
        table.Columns["Value"].MaxLength = 1000;
        table.PrimaryKey = new[] { table.Columns["Key"] };
        dapperContext.CreateDataTableIfNotExists(table, 50);
        dapperContext.SaveDataTable(table);
        return table;
    }
}