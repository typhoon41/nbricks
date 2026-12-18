namespace GMForce.Bricks.Tests.Initialization.Http.Outcomes;

/// <summary>What came back, the referrer the request carried, and whether it leaked onto the shared client.</summary>
internal sealed record PostOutcome(Greeting Received, string RequestReferrer, bool ClientReferrerSet)
{
    internal static PostOutcome Expected => new(Greeting.Hello, Addresses.Referrer.ToString(), false);

    internal static PostOutcome Of(Greeting received, FakeMessageHandler handler, HttpClient client) => new(received,
        handler.SentRequest?.Headers.Referrer?.ToString() ?? string.Empty, client.DefaultRequestHeaders.Referrer is not null);
}
