using FluentValidation;
using GMForce.Bricks.Initialization.Documentation;
using GMForce.Bricks.Tests.Initialization.Documentation.Outcomes;
using GMForce.Bricks.Tests.Initialization.Documentation.Sources;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace GMForce.Bricks.Tests.Initialization.Documentation;

internal sealed class OpenApiExtensionsFixture
{
    [TestCaseSource(typeof(DocumentationEnvironmentSource), nameof(DocumentationEnvironmentSource.Cases))]
    public async Task ServeDocumentOutsideProduction(DocumentationEnvironmentData row)
    {
        await using var application = await Started(row.Environment);
        using var client = application.GetTestClient();

        using var response = await client.GetAsync(new Uri($"/swagger/{DocumentationSettings.Version}/swagger.json", UriKind.Relative),
            TestContext.CurrentContext.CancellationToken);

        (await DocumentOutcome.Of(response, TestContext.CurrentContext.CancellationToken)).ShouldEqual(row.Expected);
    }

    [TestCaseSource(typeof(DocumentationEnvironmentSource), nameof(DocumentationEnvironmentSource.Interfaces))]
    public async Task ServeSwaggerInterfaceOutsideProduction(SwaggerInterfaceData row)
    {
        await using var application = await Started(row.Environment);
        using var client = application.GetTestClient();

        using var response = await client.GetAsync(new Uri("/api/index.html", UriKind.Relative), TestContext.CurrentContext.CancellationToken);

        response.StatusCode.ShouldEqual(row.Expected);
    }

    private static async Task<WebApplication> Started(string environment)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        _ = builder.WebHost.UseTestServer();
        _ = builder.Services.AddScoped<IValidator<BookingRequest>, BookingRequestValidator>();
        _ = builder.Services.AddFluentValidationRulesToOpenApi();
        _ = builder.Services.AddOpenApi(DocumentationSettings.Version, options => options.DescribeWith(DocumentationSettings.Settings));
        var application = builder.Build();
        _ = application.MapPost("/bookings", (BookingRequest request) => Results.NoContent());
        application.MapApiDocumentation(DocumentationSettings.Settings.ApiDetails);
        await application.StartAsync(TestContext.CurrentContext.CancellationToken);
        return application;
    }
}
