using System.Data;

namespace DapperLibrary;

public class DataTableNewRowEventArgsAllowCancel : System.EventArgs
{

    public DataTableNewRowEventArgsAllowCancel(DataRow newRow)
    {
        Row = newRow;
    }

    public bool Cancel { get; set; }

    public DataRow Row { get; }
}