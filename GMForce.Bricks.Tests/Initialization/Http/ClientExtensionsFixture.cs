using System.Text.Json;
using GMForce.Bricks.Initialization.Http;
using GMForce.Bricks.Tests.Initialization.Http.Outcomes;
using GMForce.Bricks.Tests.Initialization.Http.Sources;

namespace GMForce.Bricks.Tests.Initialization.Http;

internal sealed class ClientExtensionsFixture
{
    private static string HelloJson => JsonSerializer.Serialize(Greeting.Hello, JsonSerializerOptions.Web);

    [Test]
    public async Task SendReferrerOnRequestOnly()
    {
        using var handler = new FakeMessageHandler(HelloJson);
        using var client = new HttpClient(handler, disposeHandler: false);

        var received = await client.PostWithResponse<Greeting, Greeting>(Addresses.Api, Greeting.Hello, Addresses.Referrer,
            TestContext.CurrentContext.CancellationToken);

        PostOutcome.Of(received, handler, client).ShouldEqual(PostOutcome.Expected);
    }

    [Test]
    public async Task ReadBodylessPostResponse()
    {
        using var handler = new FakeMessageHandler(HelloJson);
        using var client = new HttpClient(handler, disposeHandler: false);

        var received = await client.PostBodylessResponse<Greeting>(Addresses.Api, TestContext.CurrentContext.CancellationToken);

        received.ShouldEqual(Greeting.Hello);
    }

    [TestCaseSource(typeof(FailedResponseSource), nameof(FailedResponseSource.Cases))]
    public async Task RejectFailedResponse(FailedResponseData row)
    {
        using var handler = new FakeMessageHandler(row.Json, row.Status);
        using var client = new HttpClient(handler, disposeHandler: false);

        var failure = await Failure.Of(() => client.PostWithResponse<Greeting, Greeting>(Addresses.Api, Greeting.Hello,
            cancellationToken: TestContext.CurrentContext.CancellationToken));

        failure.ShouldEqual(row.Expected);
    }
}
