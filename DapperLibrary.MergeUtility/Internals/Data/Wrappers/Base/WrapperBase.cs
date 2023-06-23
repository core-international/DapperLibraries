using System.Data;
using DapperLibrary.Internals.Interfaces.Data;

namespace DapperLibrary.Internals.Data.Wrappers.Base;

public abstract class WrapperBase : ITableNameWrapper
{
    public abstract DataTable DataTable { get; protected set; }

    public abstract string TableName { get; protected set; }
}