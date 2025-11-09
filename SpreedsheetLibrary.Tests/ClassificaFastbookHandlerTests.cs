#if NET45_OR_GREATER || NET7_0_OR_GREATER
using System.Diagnostics;
using CoreLibrary.Logging;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using SpreadsheetLibrary.Data;
using SpreadsheetLibrary.Properties;
using Xunit;

namespace SpreedsheetLibrary.Tests;


[Collection("Non-Parallel Collection")]
public class ClassificaFastbookHandlerTests
{
    [Theory]
    [InlineData("ClassificaFastbook.xlsx")]
    [InlineData("ClassificaFastbook.xls")]
    public async Task WhenEsportaClassificaFastbookIsDoneThenExcelFileIsCreated(string fileNameSuffix)
    {
        var fileName = Path.Combine(Environment.GetEnvironmentVariable("Temp")!, fileNameSuffix);
        if (File.Exists(fileName))
        {
            File.Delete(fileName);
        }

        var classificaFastbook = Resources.Reset;
        var sqlTexts = classificaFastbook.Split(';');

        using (var context = MockedSqlDapperContext.GetInstance())
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            context.CloseConnection = CloseConnection.WhenDataReaderCloses;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            for (var i = 0; i <= sqlTexts.Length - 1; i++)
            {
                var sqlText = sqlTexts[i];
                try
                {
                    await context.Operations.SetDataAsync(sqlText);
                }
                catch (Exception ex)
                {
#if NET6_0_OR_GREATER
                    var logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
                    if (logger?.IsEnabled(Microsoft.Extensions.Logging.LogLevel.Error)??false)
                    {
                        await (logger as System.Diagnostics.ILogger ?? new DapperLibrary.Logging.DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())).LogAsync(DiagnosticLevel.Debug,
                            ex, ex.ToString(),null);
                    }
#endif
                    Assert.Fail(ex.ToString());
                }
            }

            var table = await context.Operations.GetDataTableAsync(
                "select ISBN13, Autore, Title, Editore, Prezzo, DataPubblicazione [Data Pubblicazione], Classifica " +
                "from ClassificaFastbook where Classifica<>{0} order by Classifica",
                int.MaxValue);
            table!.ToExcel(fileName, "Classifica");
        }

        var startInfo = new ProcessStartInfo
        {
            UseShellExecute = true,
            FileName = fileName
        };
#if OPEN_EXCEL
        var process = Process.Start(startInfo);
        await TimeSpan.FromMilliseconds(5000).DelayAsync();
        if (!process!.HasExited)
        {
            process.Kill();
        }
#endif

        try
        {
            File.Delete(fileName);
        }
        catch (Exception e)
        {
            await LoggerFactory.Instance.InfoAsync(e);
        }
    }
}
#endif