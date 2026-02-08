using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var healthCheck = builder.Services.AddHealthChecks();

//if the application runnig
healthCheck.AddCheck(name: "self-live", check: () =>
{
 return HealthCheckResult.Healthy("Application is healthy");    
},
tags:new[]{"live"});


healthCheck.AddCheck(name: "self-ready", check: () =>
{
    return HealthCheckResult.Healthy("Application is ready to serve requests");
},
tags:new []{"ready"}
);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseHttpsRedirection(); // Docker da Ssl falan la uğraşmamyım diye  development altına koydum
} 

app.UseHealthChecks("/health",new HealthCheckOptions()
{
     AllowCachingResponses=false,
     Predicate=r=>r.Tags.Contains("live")

});

app.UseHealthChecks("/ready",new HealthCheckOptions()
{
    AllowCachingResponses=false,
    Predicate=r=>r.Tags.Contains("ready")
});


var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


app.MapGet("/info", (IOptions<AppOptions> _options) =>
{
     var info =new
     {
         ServiceName=_options.Value.ServiceName,
         Environment=_options.Value.EnviromentLabel,
         TimeStamp = DateTime.UtcNow
     };

     return  info;
    
}).WithDescription("GetInfo").WithName("GetInfo");


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
