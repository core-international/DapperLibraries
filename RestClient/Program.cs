using DapperLibrary.Tests.RestClient;
using RestNet8;
using System.Diagnostics;
using System.Net.Http;
using RestNet6;

namespace RestClient;

public class Program
{
    public static async Task Main(string[] args)
    {
        await TestNet6();
        await TestNet8();
    }

    private static async Task TestNet6()
    {
        using var apiFixture = new Rest6ApiFixture();
        await apiFixture.InitializeAsync();
        var httpClient = new HttpClient();
        var client = new RestNet6Client("http://localhost:5002/", httpClient);
        var response = await client.WeatherForecastAsync();

        Trace.Assert(response.Count>0);
    }

    private static async Task TestNet8()
    {
        using var apiFixture = new Rest8ApiFixture();
        await apiFixture.InitializeAsync();
        var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("http://localhost:5000/");
        var client = new RestNet8Client(httpClient);
        var response = await client.WeatherForecastAsync();

        Trace.Assert(response.Count>0);
    }
}