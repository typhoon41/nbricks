using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;

/// <summary>Whether a handler took the exception, and the problem details it wrote, read back from the response body.</summary>
internal sealed record ProblemOutcome(bool Handled, int Status, string Title, string Detail, string Instance, string[] Errors)
{
    internal static ProblemOutcome Passed => new(false, StatusCodes.Status200OK, string.Empty, string.Empty, string.Empty, []);

    internal static ProblemOutcome Unexpected(string detail) => new(true, StatusCodes.Status500InternalServerError,
        "An unexpected error occurred!", detail, Addresses.BookingsPath, []);

    internal static ProblemOutcome Invalid(params string[] errors) => new(true, StatusCodes.Status400BadRequest,
        "One or more validation errors occurred.", "Please refer to the errors property for additional details.", Addresses.BookingsPath,
        errors);

    internal static ProblemOutcome Of(bool handled, HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = reader.ReadToEnd();
        if (body.Length == 0)
        {
            return new(handled, context.Response.StatusCode, string.Empty, string.Empty, string.Empty, []);
        }

        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        return new(handled, context.Response.StatusCode, Text(root, "title"), Text(root, "detail"), Text(root, "instance"), ErrorsIn(root));
    }

    private static string Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) ? value.GetString() ?? string.Empty : string.Empty;

    private static string[] ErrorsIn(JsonElement root) => root.TryGetProperty("errors", out var errors)
        ? [.. errors.EnumerateObject().SelectMany(error => error.Value.EnumerateArray().Select(message => $"{error.Name}: {message.GetString()}"))]
        : [];
}
