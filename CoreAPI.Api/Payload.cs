namespace CoreAPI.Api;

public sealed record Payload(
    string Service,
    string Status,
    DateTimeOffset Timestamp,
    string Message
);