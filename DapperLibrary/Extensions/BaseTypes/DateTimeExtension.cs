using System;

namespace DapperLibrary.Extensions.BaseTypes;

public static class DateTimeExtension
{
    public static string ToUniversalIso8601(this DateTime dateTime)
    {
        return dateTime.ToUniversalTime().ToString("u").Replace(" ", "T");
    }
}