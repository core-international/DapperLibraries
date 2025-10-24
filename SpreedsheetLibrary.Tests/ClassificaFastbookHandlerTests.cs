#if NET45_OR_GREATER || NET7_0_OR_GREATER
using System.Diagnostics;
using CoreLibrary.Logging;
using DapperLibrary.MockSqlServer.DbContexts;
using SpreadsheetLibrary.Data;
using SpreadsheetLibrary.Properties;
using Xunit;

namespace SpreedsheetLibrary.Tests;


public class ClassificaFastbookHandlerTests
{
    [Fact]
    public async Task WhenEsportaClassificaFastbookIsDoneThenExcelFileIsCreated()
    {
        var fileName = Path.Combine(Environment.GetEnvironmentVariable("Temp")!, "ClassificaFastbook.xlsx");
        if (File.Exists(fileName))
        {
            File.Delete(fileName);
        }

        var classificaFastbook = Resources.Reset;
        var sqlTexts = classificaFastbook.Split(';');

        using (var context = MockedSqlDapperContext.GetInstance())
        {
            context.CloseConnectionWhenDataReaderCloses();
            for (var i = 0; i <= sqlTexts.Length - 1; i++)
            {
                var sqlText = sqlTexts[i];
                try
                {
                    await context.SetDataAsync(sqlText);
                }
                catch (Exception ex)
                {
                    await LoggerFactory.Instance.GetLogger().ErrorAsync(ex, ex.ToString());
                    Assert.Fail(ex.ToString());
                }
            }

            var table = await context.GetDataTableAsync(
                "select ISBN13, Autore, Title, Editore, Prezzo, DataPubblicazione [Data Pubblicazione], Classifica " +
                "from ClassificaFastbook where Classifica<>{0} order by Classifica",
                int.MaxValue);
            table!.ToExcel(fileName, "Classifica", true);
        }

        var startInfo = new ProcessStartInfo
        {
            UseShellExecute = true,
            FileName = fileName
        };
        var process = Process.Start(startInfo);
        await TimeSpan.FromMilliseconds(5000).DelayAsync();
        if (!process!.HasExited)
        {
            process.Kill();
        }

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