using System;
using System.Threading.Tasks;

/* Unmerged change from project 'SpreadsheetLibrary (net35)'
Before:
using System.Threading;
After:
using System.Threading;
using SpreadsheetLibrary;
using SpreadsheetLibrary.Internals;
using SpreadsheetLibrary.Internals.Npoi;
*/
using System.Threading;

namespace SpreadsheetLibrary.Internals.Npoi;

/// <summary>
///     Collector class.
/// </summary>
internal class Collector
{
    /// <summary>
    ///     Gets or sets a value indicating whether this <see cref="Collector" /> is finished.
    /// </summary>
    /// <value><c>true</c> if finished; otherwise, <c>false</c>.</value>
    public bool Finished { get; set; }

    /// <summary>
    ///     Does the collect.
    /// </summary>
    public async Task DoCollectAsync()
    {
        while (!Finished)
        {
            var task = new Task(() =>
            {
                Thread.Sleep(1000);
            });
            task.Start();
            await task;
            GC.Collect();
        }
    }
}