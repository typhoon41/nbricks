namespace GMForce.Bricks.Tests.Arrangement.Fakes;

/// <summary>Hands out clients over one fake handler that outlives them, and counts how often a client was asked for.</summary>
internal sealed class SingleClientFactory(string json) : IHttpClientFactory, IDisposable
{
    internal FakeMessageHandler Handler { get; } = new(json);
    internal int Created { get; private set; }
    internal HttpClient? LastClient { get; private set; }

    public HttpClient CreateClient(string name)
    {
        Created++;
        LastClient = new HttpClient(Handler, disposeHandler: false);
        return LastClient;
    }

    public void Dispose() => Handler.Dispose();
}
