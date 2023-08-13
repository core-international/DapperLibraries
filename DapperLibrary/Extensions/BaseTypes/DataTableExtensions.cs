using System.Data;
using DapperLibrary.Data;
using Newtonsoft.Json;

namespace DapperLibrary.BaseTypes;

public static class DataTableExtensions
{
    public static string ToJson(this DataTable dataTable, Formatting formatting=Formatting.Indented)
    {
        var jsonArray = new JsonArray();
        foreach (DataRow row in dataTable.Rows)
        {
            var jsonObject = new JsonObject(formatting);
            foreach (DataColumn column in dataTable.Columns)
            {
                jsonObject[column.ColumnName] = row[column].ToString();
            }
            jsonArray.Add(jsonObject);
        }
        return jsonArray.ToString(formatting);
    }
}