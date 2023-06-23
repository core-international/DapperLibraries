
using System.Data;

namespace DapperLibrary.Internals.Interfaces.Data;

internal interface ITableNameWrapper
{
    string TableName { get; }

    DataTable DataTable { get; }
}