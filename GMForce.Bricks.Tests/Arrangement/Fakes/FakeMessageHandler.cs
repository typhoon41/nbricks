using System.Net;
using System.Text;

namespace GMForce.Bricks.Tests.Arrangement.Fakes;

/// <summary>Answers every request with one JSON response and keeps the request it was sent.</summary>
internal sealed class FakeMessageHandler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
{
    internal HttpRequestMessage? SentRequest { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        SentRequest = request;
        return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
    }
}
