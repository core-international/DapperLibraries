#pragma warning disable CS0436

using RestNet8;
using System.Net.Http;
using Xunit;

namespace DapperLibrary.Tests.RestClient;

public class WeatherNet8Tests : IClassFixture<Rest8ApiFixture>
{
    [Fact]
    public async Task WeatherForecast_ReturnsData()
    {
        var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("http://localhost:5000/");
        var client = new RestNet8Client(httpClient);
        var response = await client.WeatherForecastAsync();

        Assert.NotEmpty(response);
    }
}