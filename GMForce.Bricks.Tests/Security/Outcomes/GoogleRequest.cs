namespace GMForce.Bricks.Tests.Security.Outcomes;

/// <summary>What reached Google: the key travels in a header, never in the logged URL, and a slow answer times out.</summary>
internal sealed record GoogleRequest(string Url, string ApiKey, string Referrer, TimeSpan Timeout)
{
    private const string ApiKeyHeader = "X-goog-api-key";

    internal static GoogleRequest Expected => new(Addresses.CaptchaAssessments, "api-key", Addresses.Referrer.ToString(),
        TimeSpan.FromSeconds(10));

    internal static GoogleRequest SentThrough(SingleClientFactory factory) => new(
        factory.Handler.SentRequest?.RequestUri?.ToString() ?? string.Empty,
        factory.Handler.SentRequest?.Headers.GetValues(ApiKeyHeader).Single() ?? string.Empty,
        factory.Handler.SentRequest?.Headers.Referrer?.ToString() ?? string.Empty,
        factory.LastClient?.Timeout ?? TimeSpan.Zero);
}
