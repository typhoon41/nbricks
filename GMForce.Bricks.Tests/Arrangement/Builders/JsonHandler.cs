using System.Net;
using System.Text;

namespace GMForce.Bricks.Tests.Arrangement.Builders;

/// <summary>A faked message handler that answers every request with one JSON response.</summary>
internal static class JsonHandler
{
    /// <remarks>The method is protected, so it can only be named by text.</remarks>
    private const string SendMethod = "SendAsync";

    internal static HttpMessageHandler Answering(string json, HttpStatusCode status = HttpStatusCode.OK)
    {
        var handler = A.Fake<HttpMessageHandler>();
        _ = A.CallTo(handler).Where(call => call.Method.Name == SendMethod).WithReturnType<Task<HttpResponseMessage>>()
            .ReturnsLazily(() => new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
        return handler;
    }

    extension(HttpMessageHandler handler)
    {
        internal HttpRequestMessage? SentRequest => Fake.GetCalls(handler).Single(call => call.Method.Name == SendMethod)
            .GetArgument<HttpRequestMessage>(0);
    }
}
