using System;
using System.Data;

namespace DapperLibrary;

public class DataRowChangeEventArgsAllowCancel : EventArgs
{

    public DataRowChangeEventArgsAllowCancel(DataRow row, DataRowAction action)
    {
        Row = row;
        Action = action;
    }

    public DataRowAction Action { get; }

    public bool Cancel { get; set; }

    public DataRow Row { get; }
}