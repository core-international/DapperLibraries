#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.Wrappers.Base;

public abstract class WrapperBase : ITableNameWrapper
{
    public abstract DataTable? DataTable { get; protected set; }

    public abstract string? TableName { get; protected set; }
}