namespace GMForce.Bricks.Tests.Security.Outcomes;

/// <summary>What reached Google: the key travels in a header, never in the logged URL, and a slow answer times out.</summary>
internal sealed record GoogleRequest(string Url, string ApiKey, string Referrer, TimeSpan Timeout)
{
    private const string ApiKeyHeader = "X-goog-api-key";

    internal static GoogleRequest Expected => new(Addresses.CaptchaAssessments, "api-key", Addresses.Referrer.ToString(),
        TimeSpan.FromSeconds(10));

    internal static GoogleRequest SentThrough(FakeMessageHandler handler, HttpClient client) => new(
        handler.SentRequest?.RequestUri?.ToString() ?? string.Empty,
        handler.SentRequest?.Headers.GetValues(ApiKeyHeader).Single() ?? string.Empty,
        handler.SentRequest?.Headers.Referrer?.ToString() ?? string.Empty,
        client.Timeout);
}
