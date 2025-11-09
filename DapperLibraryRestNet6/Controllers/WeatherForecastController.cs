using DapperLibrary.DbContexts;
using Microsoft.AspNetCore.Mvc;

namespace DapperLibraryRestNet6.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController(IDapperContext dapperContext) : ControllerBase
{
    private static readonly string[] Summaries =
        { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };

    [HttpGet]
    public IEnumerable<WeatherForecast6> Get()
    {
        WeatherForecast6 Selector(int index)
        {
            var dateTime = dapperContext.Operations.GetScalar<DateTime>("select dateadd(dd,{0},getdate())", index - 1);
            return new WeatherForecast6
            {
                Date = dateTime,
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            };
        }

        return Enumerable.Range(1, 5).Select(Selector)
            .ToArray();
    }
}