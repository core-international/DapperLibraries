#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif

namespace DapperLibrary.Interfaces.Data;

internal interface ITableNameWrapper
{
    string? TableName { get; }

    DataTable? DataTable { get; }
}