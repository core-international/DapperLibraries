using System;

namespace DapperLibrary.Data;

public sealed class ColumnTypeInfo
{
    public Type DataType { get; set; } = typeof(string);
    public int? StringLength { get; set; } // Only for string
}