using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;

namespace GMForce.Bricks.Tests.Arrangement;

internal sealed class FakeMessageHandler(HttpResponseMessage response) : HttpMessageHandler
{
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "Disposal is handled by HttpClient")]
    internal static HttpClient ClientWith(string json, HttpStatusCode status = HttpStatusCode.OK)
        => new(HandlerWith(json, status));

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "Disposal is handled by the handler")]
    internal static FakeMessageHandler HandlerWith(string json, HttpStatusCode status = HttpStatusCode.OK) => new(new HttpResponseMessage(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    });

    internal HttpRequestMessage? SentRequest { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        SentRequest = request;
        return Task.FromResult(response);
    }
}
