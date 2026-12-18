using System.Net;
using System.Text.Json;

namespace GMForce.Bricks.Tests.Initialization.Documentation.Outcomes;

/// <summary>The status of the document request and, when served, its version, info and one FluentValidation-derived rule.</summary>
internal sealed record DocumentOutcome(HttpStatusCode Status, string OpenApi, string Title, string Version, string ContactEmail,
    int NameMinimumLength)
{
    internal static DocumentOutcome Missing => new(HttpStatusCode.NotFound, string.Empty, string.Empty, string.Empty, string.Empty, 0);

    internal static DocumentOutcome Served => new(HttpStatusCode.OK, "3.2.0", DocumentationSettings.Settings.Title,
        DocumentationSettings.Version, Emails.Developer, 1);

    internal static async Task<DocumentOutcome> Of(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            return Missing with { Status = response.StatusCode };
        }

        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        var root = document.RootElement;
        var info = root.GetProperty("info");
        var name = root.GetProperty("components").GetProperty("schemas").GetProperty(nameof(BookingRequest)).GetProperty("properties")
            .GetProperty("name");
        return new(response.StatusCode, root.GetProperty("openapi").GetString() ?? string.Empty, info.GetProperty("title").GetString() ?? string.Empty,
            info.GetProperty("version").GetString() ?? string.Empty, info.GetProperty("contact").GetProperty("email").GetString() ?? string.Empty,
            name.TryGetProperty("minLength", out var minimumLength) ? minimumLength.GetInt32() : 0);
    }
}
