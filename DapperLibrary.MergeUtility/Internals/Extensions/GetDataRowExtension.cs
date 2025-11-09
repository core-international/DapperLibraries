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
    extension(DataRow dataRow)
    {
        public IInstanceDictionary<string, object>? GetDataRowValues()
        {
            return dataRow.GetDataRowValues(StringComparer.InvariantCultureIgnoreCase);
        }

        public IInstanceDictionary<string, object>? GetDataRowValues(StringComparer stringComparer)
        {
            return new DataTableHandler().GetDataRowValues(dataRow, stringComparer);
        }
    }
}