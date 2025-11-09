#if NETSTANDARD
using System.Text.Json;
#else
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DataTableJsonExtension
{
    public static string ToJson(this DataTable table)
    {
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }
#if NETSTANDARD
        // Implementation for .NET Standard using System.Text.Json
        var rows = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, 
            object?>>();
        foreach (DataRow row in table.Rows)
        {
            var rowDict = new System.Collections.Generic.Dictionary<string, object?>();
            foreach (DataColumn column in table.Columns)
            {
                var value = row[column];
                rowDict[column.ColumnName] = value == DBNull.Value ? null : value;
            }
            rows.Add(rowDict);
        }
        var options = new JsonSerializerOptions
        {
            WriteIndented = true // Optional: Makes the JSON output more readable
        };
        return JsonSerializer.Serialize(rows, options);
#else
        // Implementation for .NET Framework 4.0 using Newtonsoft.Json
        var rows = new JArray();
        foreach (DataRow row in table.Rows)
        {
            var rowObject = new JObject();
            foreach (DataColumn column in table.Columns)
            {
                var value = row[column];
                rowObject[column.ColumnName] = value == DBNull.Value ? JValue.CreateNull() : JToken.FromObject(value);
            }

            rows.Add(rowObject);
        }

        return rows.ToString(Formatting.Indented); 
#endif
    }
}