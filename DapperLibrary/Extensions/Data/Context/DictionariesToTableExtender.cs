using System.Collections.Generic;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context
{
    public static class DictionariesToTableExtender
    {
        public static void ToDatabaseTable(this DapperContext dapperContext,
            Dictionary<string, Dictionary<string, string>> dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                var keyValueModels = dictionary[key].Select(i => new KeyValueModel(i.Key, i.Value));
                ToDatabaseTable(dapperContext, keyValueModels, key);
            }
        }

        public static void ToDatabaseTable(this DapperContext dapperContext, IEnumerable<KeyValueModel> keyValueModels, string tableName)
        {
            var table = keyValueModels.ToDataTable();
            table.TableName = tableName;
            table.Columns["Key"].MaxLength = 50;
            table.Columns["Value"].MaxLength = 1000;
            table.PrimaryKey = new[] { table.Columns["Key"] };
            dapperContext.CreateDataTableIfNotExists(table, 50, null);
            dapperContext.SaveDataTable(table);
        }
    }
}