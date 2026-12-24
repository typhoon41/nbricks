# nbricks

Bootstrapping for ASP.NET Core 11 APIs: Autofac, FluentValidation, EF Core with domain events, Serilog, OpenTelemetry,
problem details and OpenAPI with Swagger UI, wired by one runner.

```sh
dotnet add package GMForce.Bricks
dotnet add package Microsoft.AspNetCore.OpenApi   # in the API project that calls AddOpenApi
```

## Upgrading from 0.3

- The package targets `net11.0` only and depends on GMForce.NDDD 1.0.
- OpenAPI comes from the built-in ASP.NET Core generator instead of Swashbuckle. Replace `services.AddSwaggerIn(...)` with
  `builder.Services.AddOpenApi(settings.ApiDetails.Version, options => options.DescribeWith(settings))` in the API
  project, reference `Microsoft.AspNetCore.OpenApi` there, and replace `app.UseSwaggerIn(...)` with
  `application.MapApiDocumentation(settings.ApiDetails)`.
  `OpenApiSettings.OnConfiguringSwagger` is gone: configure `OpenApiOptions` in the `AddOpenApi` callback. XML comments
  need `<GenerateDocumentationFile>true</GenerateDocumentationFile>` in that project. Document and UI URLs are unchanged.
- Validation uses FluentValidation 12 through Bricks' own asynchronous filter. Remove any FluentValidation.AspNetCore
  reference; `MustAsync` rules now run.
- Renamed: `ClientExtensions.PostWithResponseAsync` and `PostBodylessResponseAsync` lose the `Async` suffix, as do
  `IHoldDispatcherStorage.EnqueueAsync`, `DequeueAsync` and `ReadAllAsync`.
- Serilog reads the host configuration, so environment-specific `appsettings` and other configuration sources apply.
- Error responses are written by problem details services: they now carry `type` and `traceId`, and follow the
  request's `Accept` header.
- Telemetry uses the native .NET 11 sources and meters and is exported over OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is
  set; the OpenTelemetry instrumentation packages are no longer referenced.

## Code analysis

`Deployment/code-analysis.yml` runs the shared
[toolkit analysis](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md) on a schedule. Findings are in
[GitHub code scanning](https://github.com/typhoon41/nbricks/security/code-scanning) and
[SonarQube Cloud](https://sonarcloud.io/dashboard?id=typhoon41_nbricks), and each Azure DevOps run that analyses the code has
a summary and the test coverage. Weekly and manual runs add a mutation report; a week without code changes is skipped.

## Releases

Every release is listed on [GitHub releases](https://github.com/typhoon41/nbricks/releases) with notes generated from
the commit messages. A release happens when a merged pull request bumps `<Version>` in
`GMForce.Bricks/GMForce.Bricks.csproj`; see the
[commit convention](https://github.com/typhoon41/toolkit/blob/main/release/docs/CONTRIBUTING.md).
