using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api;

public class WeatherFunctions
{
    private readonly ILogger<WeatherFunctions> _logger;

    public WeatherFunctions(ILogger<WeatherFunctions> logger)
    {
        _logger = logger;
    }

    [Function("WeatherFunctions")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", Route="weather")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        
        // Fake 5 weather reports and return as JSON

        var results = new List<Weather>();
        for (var i = 1; i <= 5; i++)
        {
            results.Add(new Weather
            {
                Date = DateTime.Now.AddDays(i),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = "Sample Summary"
            });
        }

        return new OkObjectResult(results); 
        
    }
    
    public class Weather
    {
        public DateTime Date { get; set; }
        public int TemperatureC { get; set; }
        public string Summary { get; set; }
    }

}