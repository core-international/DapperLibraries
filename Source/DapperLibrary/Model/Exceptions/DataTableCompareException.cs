using System;

namespace DapperLibrary;

public class DataTableCompareException : Exception
{
    public DataTableCompareException(string? message) : base(message)
    {
    }
}