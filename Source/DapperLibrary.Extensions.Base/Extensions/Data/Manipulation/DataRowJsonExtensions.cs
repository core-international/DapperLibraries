#if NETSTANDARD
using System.Collections.Generic;
using System.Text.Json;
#else
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DataRowJsonExtensions
{
    public static string ToJson(this DataRow row)
    {
#if NETSTANDARD
        if (row == null)
        {
            throw new ArgumentNullException(nameof(row));
        }
        var jsonObject = new Dictionary<string, object?>();
        foreach (DataColumn column in row.Table.Columns)
        {
            var value = row[column];
            jsonObject[column.ColumnName] = value == DBNull.Value ? null : value;
        }
        var options = new JsonSerializerOptions
        {
            WriteIndented = true // Optional: Makes the JSON output more readable
        };
        return JsonSerializer.Serialize(jsonObject, options);

#else

        if (row == null)
        {
            throw new ArgumentNullException(nameof(row));
        }
        var jsonObject = new JObject();
        foreach (DataColumn column in row.Table.Columns)
        {
            var value = row[column];
            jsonObject[column.ColumnName] = value == DBNull.Value ? JValue.CreateNull() : JToken.FromObject(value);
        }
        return jsonObject.ToString(Formatting.Indented);
#endif
    }

}