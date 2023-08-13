using System;
using System.Threading.Tasks;

namespace SpreadsheetLibrary.Npoi;

internal class Collector
{
    public bool Finished { get; set; }

    public async Task DoCollectAsync()
    {
        while (!Finished)
        {
            await TimeSpan.FromMilliseconds(1000).DelayAsync();
            GC.Collect();
        }
    }
}