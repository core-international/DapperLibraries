#if NET461
extern alias ms;
using DataRow = ms::System.Data.DataRow;
#else
using DataRow = System.Data.DataRow;
#endif
using System;
using CoreLibrary.Collections;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Extensions;

internal static class GetDataRowExtension
{
    public static IInstanceDictionary<string, object>? GetDataRowValues(this DataRow dataRow)
    {
        return dataRow.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
    }

    public static IInstanceDictionary<string, object>? GetDataRowValues(this DataRow dataRow,
        StringComparer stringComparer)
    {
        return DataTableHandler.GetDataRowValues(dataRow, stringComparer);
    }
}