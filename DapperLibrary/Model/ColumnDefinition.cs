using System;
using Newtonsoft.Json;

namespace DapperLibrary.Model;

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