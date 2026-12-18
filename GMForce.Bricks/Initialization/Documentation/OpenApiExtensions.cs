using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Hosting;

namespace GMForce.Bricks.Initialization.Documentation;

/// <summary>
/// The API calls <c>AddOpenApi(settings.ApiDetails.Version, options => options.DescribeWith(settings))</c> itself:
/// the ASP.NET Core source generator adds XML documentation comments only to <c>AddOpenApi</c> calls in the
/// project that holds them.
/// </summary>
public static class OpenApiExtensions
{
    private const string DocumentRoute = "/swagger/{documentName}/swagger.json";

    extension(OpenApiOptions options)
    {
        public OpenApiOptions DescribeWith(OpenApiSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            _ = options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = settings.Info();
                return Task.CompletedTask;
            });
            _ = options.AddFluentValidationRules();
            return options;
        }
    }

    extension(WebApplication application)
    {
        /// <summary>Serves the OpenAPI documents and the Swagger UI at <c>/api</c>, outside Production only.</summary>
        public void MapApiDocumentation(params ApiDetails[] apiDetails)
        {
            if (application.Environment.IsProduction())
            {
                return;
            }

            _ = application.MapOpenApi(DocumentRoute);
            _ = application.UseSwaggerUI(options =>
            {
                options.RoutePrefix = "api";
                foreach (var apiDetail in apiDetails)
                {
                    options.SwaggerEndpoint(DocumentRoute.Replace("{documentName}", apiDetail.Version, StringComparison.Ordinal),
                        apiDetail.Description);
                }
            });
        }
    }
}
