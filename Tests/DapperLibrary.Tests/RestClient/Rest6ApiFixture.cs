using System.Diagnostics;
using System.Net.Http;
#if USES_XUNIT
using Xunit;
#endif

namespace DapperLibrary.Tests.RestClient;

public class Rest6ApiFixture :
#if USES_XUNIT
    IAsyncLifetime
#else
    IDisposable
#endif
{
    private Process? _process;
    private static readonly Uri BaseUri = new("http://localhost:5002");

    public async Task InitializeAsync()
    {
        var projectPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                @"..\..\..\..\DapperLibraryRestNet6\DapperLibraryRestNet6.csproj"));

        // CI builds the solution first, so the two hosts need not rebuild the same projects at the same time.
        var noBuild = Environment.GetEnvironmentVariable("CI") == "true" ? "--no-build " : string.Empty;

        _process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                // The OpenAPI document exists only in Development, and launchSettings.json, which would select it, is
                // not in git.
                Arguments = $"run {noBuild}--no-launch-profile --project \"{projectPath}\" -- --urls {BaseUri} --environment Development",
            }
        };

        _process.Start();

        await WaitUntilAvailableAsync();
    }

#if USES_XUNIT
    public async Task DisposeAsync()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill();
#if NET8_0_OR_GREATER
            await _process.WaitForExitAsync();
#else
            await System.Diagnostics.ProcessExtensions.WaitForExitAsync(_process);
#endif
        }

        _process = null;
    }
#else
    ~Rest6ApiFixture()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill();
            _process.WaitForExit();
        }
        _process = null;
    }
#endif

    private static async Task WaitUntilAvailableAsync()
    {
        using var http = new HttpClient();
        var timeout = DateTime.UtcNow.AddSeconds(120);

        while (DateTime.UtcNow < timeout)
        {
            try
            {
                var response = await http.GetAsync($"{BaseUri}swagger/v1/swagger.json");
                if (response.IsSuccessStatusCode)
                    return;
            }
            catch(Exception ex)
            {
                await LoggerFactoryContainer.Instance.LoggerFactory.DebugAsync(ex);
            }

            await Task.Delay(500);
        }

        throw new TimeoutException("Web API did not start within 120 seconds.");
    }

}