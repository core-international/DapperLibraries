using System.Data;
using System.Data.Common;
using DapperLibrary.Internals.Data.Wrappers.Base;

namespace DapperLibrary.Internals.Data.Wrappers;

public class DataTableWrapper : WrapperBase
{
    public DataTableWrapper(DataTable dataTable)
    {
        InitDataTable(dataTable);
    }

    public override DataTable DataTable { get; protected set; }

    public override string TableName
    {
        get => DataTable.TableName;
        protected set => DataTable.TableName = value;
    }

    public static implicit operator DataTableWrapper(DataTable dataTable)
    {
        return new DataTableWrapper(dataTable);
    }

    public static implicit operator DataTable(DataTableWrapper dataTableWrapper)
    {
        return dataTableWrapper.DataTable;
    }

    public static implicit operator DbDataReader(DataTableWrapper dataTableWrapper)
    {
        return new DataTableReader(dataTableWrapper.DataTable);
    }

    private void InitDataTable(DataTable dataTable)
    {
        DataTable = dataTable;
    }
}