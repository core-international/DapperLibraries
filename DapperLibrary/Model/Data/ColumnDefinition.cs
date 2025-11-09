#if NETSTANDARD
using System;
using System.Text.Json;

namespace DapperLibrary.Data;

public class ColumnDefinition
{
    public ColumnDefinition(string columnName, Type columnType)
    {
        ColumnName = columnName;
        ColumnType = columnType;
    }

    public string ColumnName { get; set; }

    public Type ColumnType { get; set; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(new
        {
            ColumnName,
            ColumnType = ColumnType.FullName
        });
    }
}
#else
using System;
using Newtonsoft.Json;

namespace DapperLibrary.Data;

public class ColumnDefinition
{
    public ColumnDefinition(string columnName, Type columnType)
    {
        ColumnName = columnName;
        ColumnType = columnType;
    }

    public string ColumnName { get; set; }

    public Type ColumnType { get; set; }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
#endif