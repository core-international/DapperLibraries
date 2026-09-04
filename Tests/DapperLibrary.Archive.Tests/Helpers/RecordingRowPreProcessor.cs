using System.Data;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Extensions.Archive.Tests.Helpers;

/// <summary>
/// Rewrites one column of every row on its way to the database and records that it was called.
/// The point of the hook is that it runs after the table has been created or emptied but before the
/// rows are written, so a test can prove both the ordering and that the rewritten values are what
/// actually land in the table.
/// </summary>
public sealed class RecordingRowPreProcessor : IRowPreProcessor
{
    private readonly string _columnName;
    private readonly Func<object?, object?> _rewrite;

    public RecordingRowPreProcessor(string columnName, Func<object?, object?> rewrite)
    {
        _columnName = columnName;
        _rewrite = rewrite;
    }

    public int Invocations { get; private set; }

    public string? LastConnectionStringName { get; private set; }

    public string? LastTableName { get; private set; }

    public Task PreProcessBeforeSaveAsync(DataTable? tableToProcess, IDapperContext dapperContext,
        string connectionStringName, IProgressNotifier? progressNotifier = null)
    {
        Invocations++;
        LastConnectionStringName = connectionStringName;
        LastTableName = tableToProcess?.TableName;
        if (tableToProcess != null && tableToProcess.Columns.Contains(_columnName))
        {
            foreach (DataRow row in tableToProcess.Rows)
            {
                row[_columnName] = _rewrite(row[_columnName]) ?? DBNull.Value;
            }
        }

        return Task.CompletedTask;
    }
}
