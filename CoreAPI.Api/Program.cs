using CoreAPI.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("api/health", () =>
{
    var payload = new Payload(
        Service: "CoreAPI",
        Status: "Up",
        Timestamp: DateTimeOffset.UtcNow,
        Message: "CI/CD pipeline is healthy"
        );
    
    return TypedResults.Ok(payload);
}).WithName("HealthCheck");

app.Run();
