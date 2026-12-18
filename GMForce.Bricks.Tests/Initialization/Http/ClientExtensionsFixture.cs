using System.Net;
using System.Text.Json;
using GMForce.Bricks.Initialization.Http;
using GMForce.Bricks.Tests.Arrangement;
using NUnit.Framework;
using Shouldly;

namespace GMForce.Bricks.Tests.Initialization.Http;

internal sealed class ClientExtensionsFixture
{
    private static JsonSerializerOptions CamelCase => new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    [Test]
    public async Task PostWithResponseSuccessDeserializes()
    {
        using var client = FakeMessageHandler.ClientWith(JsonSerializer.Serialize(new { value = "ok" }, CamelCase));

        var result = await client.PostWithResponse<string, JsonElement>("http://test.example/api", "data");

        result.GetProperty("value").GetString().ShouldBe("ok");
    }

    [Test]
    public async Task PostWithResponseWithReferrerSetsHeader()
    {
        using var handler = FakeMessageHandler.HandlerWith(JsonSerializer.Serialize(new { value = "ok" }, CamelCase));
        using var client = new HttpClient(handler);
        var referrer = new Uri("https://referrer.example");

        _ = await client.PostWithResponse<string, JsonElement>("http://test.example/api", "data", referrer);

        handler.SentRequest?.Headers.Referrer.ShouldBe(referrer);
    }

    [Test]
    public async Task PostWithResponseFailureStatusThrows()
    {
        using var client = FakeMessageHandler.ClientWith("{}", HttpStatusCode.BadRequest);

        Task act()
        {
            return client.PostWithResponse<string, JsonElement>("http://test.example/api", "data");
        }

        await Should.ThrowAsync<HttpRequestException>(act);
    }

    [Test]
    public async Task PostWithResponseNullBodyThrows()
    {
        using var client = FakeMessageHandler.ClientWith("null");

        Task act()
        {
            return client.PostWithResponse<string, string>("http://test.example/api", "data");
        }

        await Should.ThrowAsync<InvalidOperationException>(act);
    }

    [Test]
    public async Task PostBodylessResponseSuccessDeserializes()
    {
        using var client = FakeMessageHandler.ClientWith(JsonSerializer.Serialize(new { value = "ok" }, CamelCase));

        var result = await client.PostBodylessResponse<JsonElement>("http://test.example/api");

        result.GetProperty("value").GetString().ShouldBe("ok");
    }
}
