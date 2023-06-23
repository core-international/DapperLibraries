using System;
using System.Threading.Tasks;
using System.Threading;

namespace SpreadsheetLibrary.Internals.Npoi;

internal class Collector
{
    public bool Finished { get; set; }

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