#pragma warning disable CS0436

using RestNet6;
using System.Net.Http;
using Xunit;

namespace DapperLibrary.Tests.RestClient;

public class WeatherNet6Tests : IClassFixture<Rest6ApiFixture>
{
    [Fact]
    public async Task WeatherForecast_ReturnsData()
    {
        var httpClient = new HttpClient();
        var client = new RestNet6Client("http://localhost:5002/", httpClient);
        var response = await client.WeatherForecastAsync();

        Assert.NotEmpty(response);
    }
}