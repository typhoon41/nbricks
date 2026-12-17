using Microsoft.OpenApi;

namespace GMForce.Bricks.Initialization.Documentation;

public record OpenApiSettings
{
    public string Email { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ApiDetails ApiDetails { get; set; } = new ApiDetails();

    internal OpenApiInfo Info() => new()
    {
        Version = ApiDetails.Version,
        Title = Title,
        Description = Description,
        Contact = new OpenApiContact
        {
            Name = ApiDetails.Description,
            Url = new Uri(Location),
            Email = Email
        }
    };
}
