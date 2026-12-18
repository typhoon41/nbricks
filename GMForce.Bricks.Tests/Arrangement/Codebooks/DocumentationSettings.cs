using GMForce.Bricks.Initialization.Documentation;

namespace GMForce.Bricks.Tests.Arrangement.Codebooks;

internal static class DocumentationSettings
{
    internal const string Version = "v1";

    internal static OpenApiSettings Settings => new()
    {
        Title = "Salon API",
        Description = "Bookings and calendar",
        Email = Emails.Developer,
        Location = "https://salon.example/",
        ApiDetails = new ApiDetails { Version = Version, Description = "Salon" }
    };
}
