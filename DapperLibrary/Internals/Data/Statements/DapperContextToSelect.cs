using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Statements;

internal class DapperContextToSelect
{
    private readonly IDapperContext? _database;
    private readonly DataTable? _dataTable;

    public DapperContextToSelect(IDapperContext? database, DataTable? dataTable)
    {
        _database = database;
        _dataTable = dataTable;
    }

    public string ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames)
    {
        return ToSelect(null, out _, selectIdentity, useIdentityInitializer, false, 
            columnNames);
    }

    public string ToSelect(IDapperContext? database, out object[]? values,
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
    {
        database ??= _database;

        var noRows = (_dataTable?.Rows.Count??0) == 0;
        if (noRows)
        {
            if (useIdentityInitializer)
            {
                selectIdentity = true;
            }

            _dataTable?.Rows.Add(_dataTable.NewRow());
        }

        var returnValue = DataTableToSelect.GetSelectToFillWithData(_dataTable, database, out values,
            selectIdentity, useIdentityInitializer, columnNames, noRows, useValues);

        return returnValue.Append(noRows ? " WHERE 0=1" : string.Empty).ToString();
    }

}