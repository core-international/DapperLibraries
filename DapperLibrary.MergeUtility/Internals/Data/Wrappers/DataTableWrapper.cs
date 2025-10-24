#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataTableReader = ms::System.Data.DataTableReader;
#else
using DataTable = System.Data.DataTable;
using DbDataReader = System.Data.Common.DbDataReader;
using DataTableReader = System.Data.DataTableReader;
#endif
using DapperLibrary.Data.Wrappers.Base;

namespace DapperLibrary.Data.Wrappers;

public class DataTableWrapper : WrapperBase
{
    public DataTableWrapper(DataTable? dataTable)
    {
        InitDataTable(dataTable);
    }

    public override DataTable? DataTable { get; protected set; }

    public override string? TableName
    {
        get => DataTable?.TableName;
        protected set
        {
            if (DataTable != null)
            {
                DataTable.TableName = value;
            }
        }
    }

    public static implicit operator DataTableWrapper(DataTable? dataTable)
    {
        return new DataTableWrapper(dataTable);
    }

    public static implicit operator DataTable?(DataTableWrapper dataTableWrapper)
    {
        return dataTableWrapper.DataTable;
    }

    public static implicit operator DbDataReader(DataTableWrapper dataTableWrapper)
    {
        return new DataTableReader(dataTableWrapper.DataTable??new DataTable());
    }

    private void InitDataTable(DataTable? dataTable)
    {
        DataTable = dataTable;
    }
}