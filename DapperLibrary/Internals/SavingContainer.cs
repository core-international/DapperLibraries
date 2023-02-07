using System.Data;
using System.Data.Common;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Internals;

internal class SavingContainer
{
    private readonly int _numberOfChanges;
    private readonly IProgressNotifier? _progressNotifier;
    private int _currentProgress;

    public SavingContainer(int numberOfChanges, IProgressNotifier? progressNotifier)
    {
        _numberOfChanges = numberOfChanges;
        _progressNotifier = progressNotifier;
    }

    public DataRow? Row { get; set; }

    public void Factory_RowUpdated(object sender, RowUpdatedEventArgs e)
    {
        _currentProgress++;
        _progressNotifier?.SetProgress(_currentProgress, _numberOfChanges);
    }

    public void Factory_RowUpdating(object? sender, RowUpdatingEventArgs e)
    {
        Row = e.Row;
    }
}