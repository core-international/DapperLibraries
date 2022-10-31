using System;

namespace DapperLibrary.Exceptions;

public class DataTableCompareException : Exception
{
    public DataTableCompareException(string? message) : base(message)
    {
    }
}