using System;
using System.ComponentModel;
using System.Data;

namespace DapperLibrary.Data.Manipulation;

internal class TablePosition : ITablePosition
{

    private int _allowOverBy;

    [Browsable(false)]
    public int Position { get; private set; }

    public bool Bof(DataTable? dataTableToProcess)
    {
        return dataTableToProcess != null && Position == 0 - _allowOverBy && Count(dataTableToProcess) > 0;
    }

    public int Count(DataTable? dataTableToProcess)
    {
        var dt = dataTableToProcess;
        if (dt == null)
        {
            return 0;
        }

        return dt.Rows.Count;
    }

    public int Delete(DataTable dataTableToProcess)
    {
        return Delete(dataTableToProcess, Position);
    }

    public int Delete(DataTable dataTableToProcess, int position)
    {
        if (position < 0 || Count(dataTableToProcess) < position)
        {
            return 0;
        }

        dataTableToProcess.Rows[position].Delete();
        if (SaveData != null)
        {
            SaveData(this, new ValueEventArgs<int>(1));
        }

        return 1;
    }

    public bool Eof(DataTable dataTableToProcess)
    {
        if (dataTableToProcess != null && Position < dataTableToProcess.Rows.Count + _allowOverBy)
        {
            return false;
        }

        return true;
    }

    public bool MoveFirst(DataTable dataTableToProcess)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            SetPosition(dataTableToProcess, 0);
            return true;
        }

        SetPosition(dataTableToProcess, -1);
        return false;
    }

    public bool MoveLast(DataTable dataTableToProcess)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            SetPosition(dataTableToProcess, dataTableToProcess.Rows.Count - 1);
            return true;
        }

        SetPosition(dataTableToProcess, -1);
        return false;
    }

    public bool MoveNext(DataTable dataTableToProcess)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            if (Position + 1 < dataTableToProcess.Rows.Count + _allowOverBy)
            {
                SetPosition(dataTableToProcess, Position + 1);
            }

            return true;
        }

        SetPosition(dataTableToProcess, -1);
        return false;
    }

    public bool MovePrevious(DataTable dataTableToProcess)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            if (Position - 1 >= 0 - _allowOverBy)
            {
                SetPosition(dataTableToProcess, Position - 1);
            }

            return true;
        }

        SetPosition(dataTableToProcess, -1);
        return false;
    }

    public bool MoveRelative(DataTable dataTableToProcess, int offset)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            if (Position + offset < dataTableToProcess.Rows.Count + _allowOverBy &&
                Position >= 0 - _allowOverBy)
            {
                SetPosition(dataTableToProcess, Position + offset);
            }

            return true;
        }

        SetPosition(dataTableToProcess, -1);
        return false;
    }

    public bool MoveTo(DataTable dataTableToProcess, int position)
    {
        if (dataTableToProcess.Rows.Count > 0)
        {
            if (position < dataTableToProcess.Rows.Count + _allowOverBy && position >= 0 - _allowOverBy)
            {
                SetPosition(dataTableToProcess, position);
                return true;
            }
        }
        else
        {
            SetPosition(dataTableToProcess, -1);
        }

        return false;
    }

    public event EventHandler<ValueEventArgs<int>>? SaveData;

    public bool SetPosition(DataTable dataTableToProcess, int newPosition)
    {
        var datatable = dataTableToProcess;
        if (datatable != null && datatable.Rows.Count + _allowOverBy >= newPosition &&
            newPosition >= 0 - _allowOverBy)
        {
            Position = newPosition;
            return true;
        }

        if (datatable != null)
        {
            Position = datatable.Rows.Count;
        }

        return false;
    }

    public int GetAllowOverBy()
    {
        return _allowOverBy;
    }

    public void SetAllowOverBy(DataTable dataTableToProcess, int value)
    {
        _allowOverBy = value;
        MoveTo(dataTableToProcess, -_allowOverBy);
    }

}