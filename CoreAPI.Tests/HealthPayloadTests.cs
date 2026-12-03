using CoreAPI.Api;

namespace CoreAPI.Tests;

public class HealthPayloadTests
{
    [Fact]
    public void Should_create_payload_eith_expected_values()
    {
        var timestamp = DateTimeOffset.UtcNow;
        var payload = new Payload(
            Service: "CoreAPI",
            Status: "Up",
            Timestamp: timestamp,
            Message: "CI/CD pipeline is healthy"
            );
        
        Assert.Equal("CoreAPI", payload.Service);
        Assert.Equal("Up", payload.Status);
        Assert.Equal(timestamp, payload.Timestamp);
        Assert.Equal("CI/CD pipeline is healthy", payload.Message);
    }
}
