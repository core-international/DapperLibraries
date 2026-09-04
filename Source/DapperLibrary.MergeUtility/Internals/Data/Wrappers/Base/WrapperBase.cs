#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.Wrappers.Base;

public abstract class WrapperBase : ITableNameWrapper
{
    public abstract DataTable? DataTable { get; protected internal set; }

    public abstract string? TableName { get; protected internal set; }
}