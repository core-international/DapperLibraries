using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Internals.Data.Helpers;

internal static class ToDbTypeHelper
{
    public static Enum ToDbType(DapperContext database, Type fieldType, out string dateTimeOffsetType)
    {
        return new DatabaseTypesHelper(database).DotNetToDbType(fieldType, out _, out dateTimeOffsetType);
    }
}