using System;
using System.Data;
using CoreLibrary.Interfaces.Collections;
using DapperLibrary.Internals.Data.Helpers;

namespace DapperLibrary.Internals.Extensions;

internal static class GetDataRowExtension
{
    public static IInstanceDictionary<string, object> GetDataRowValues(this DataRow dataRow)
    {
        return dataRow.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
    }

    public static IInstanceDictionary<string, object> GetDataRowValues(this DataRow dataRow,
        StringComparer stringComparer)
    {
        return DataTableHandler.GetDataRowValues(dataRow, stringComparer);
    }
}