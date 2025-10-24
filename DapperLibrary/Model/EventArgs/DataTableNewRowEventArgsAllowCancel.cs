using System;
using System.Data;

namespace DapperLibrary;

public class DataTableNewRowEventArgsAllowCancel : EventArgs
{

    public DataTableNewRowEventArgsAllowCancel(DataRow newRow)
    {
        Row = newRow;
    }

    public bool Cancel { get; set; }

    public DataRow Row { get; }
}