#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif

namespace DapperLibrary.Interfaces.Data;

internal interface ITableNameWrapper
{
    string? TableName { get; }

    DataTable? DataTable { get; }
}