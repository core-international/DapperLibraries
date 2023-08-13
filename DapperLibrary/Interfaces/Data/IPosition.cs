using System;

namespace DapperLibrary.Data;

public interface IPosition
{
    int Position { get; }

    bool Bof();

    int Count();

    int Delete();

    int Delete(int position);

    bool Eof();

    int GetAllowOverBy();

    bool MoveFirst();

    bool MoveLast();

    bool MoveNext();

    bool MovePrevious();

    bool MoveRelative(int offset);

    bool MoveTo(int position);

    event EventHandler<ValueEventArgs<int>> SaveData;

    void SetAllowOverBy(int value);

    bool SetPosition(int newPosition);
}