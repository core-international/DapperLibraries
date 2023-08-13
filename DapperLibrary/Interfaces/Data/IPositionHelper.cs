using System;
using System.Data;

namespace DapperLibrary.Data;

public interface IPositionHelper
{
    int Position { get; }

    bool Bof(DataTable dataTableToProcess);

    int Count(DataTable dataTableToProcess);

    int Delete(DataTable dataTableToProcess);

    int Delete(DataTable dataTableToProcess, int position);

    bool Eof(DataTable dataTableToProcess);

    int GetAllowOverBy();

    bool MoveFirst(DataTable dataTableToProcess);

    bool MoveLast(DataTable dataTableToProcess);

    bool MoveNext(DataTable dataTableToProcess);

    bool MovePrevious(DataTable dataTableToProcess);

    bool MoveRelative(DataTable dataTableToProcess, int offset);

    bool MoveTo(DataTable dataTableToProcess, int position);

    event EventHandler<ValueEventArgs<int>> SaveData;

    void SetAllowOverBy(DataTable dataTableToProcess, int value);

    bool SetPosition(DataTable dataTableToProcess, int newPosition);
}