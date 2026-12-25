# AGENTS.md

This file provides guidance to agents when working with code in this repository.

## What this is

`GMForce.Bricks`: a NuGet library that bootstraps ASP.NET Core 11 APIs. It wires Autofac, FluentValidation, EF Core,
Serilog, OpenTelemetry, problem details and the built-in OpenAPI generator into one runner. It is consumed by other
projects and is not a runnable application itself.

NuGet: `https://www.nuget.org/packages/GMForce.Bricks`
Repo: `https://github.com/typhoon41/nbricks`

## Commands

```sh
dotnet restore --locked-mode                          # fails when the library's packages.lock.json is out of date
dotnet build --configuration Release --no-restore     # warnings are errors
dotnet test --configuration Release --no-build        # NUnit, GMForce.Bricks.Tests
dotnet pack GMForce.Bricks --configuration Release    # local check only; CI packs the release
```

CI runs the same restore, build and test (`Deployment/Templates/build.yaml`) before the toolkit packs the package.

## Architecture

```
GMForce.Bricks/
├── ApiRunner.cs, ApplicationRunner.cs   The runner: Serilog bootstrap, Autofac, services, pipeline
├── Configuration/      ResolveFrom<T>(section), DeveloperContact
├── Initialization/
│   ├── Documentation/  DescribeWith(OpenApiSettings) and MapApiDocumentation: OpenAPI + Swagger UI outside Production
│   ├── Exceptions/     ValidationExceptionHandler (400), UnexpectedExceptionHandler (500), as IExceptionHandler
│   ├── Filters/        FluentValidationFilter, DomainConflictFilter (409), TransactionFilter, RollbackTransactionFilter
│   ├── Injection/      AddMvc, Autofac registration helpers, OrmModule, FiltersModule
│   ├── Middlewares/    LocalizationMiddleware, AutofacExceptionMiddleware
│   └── AspireExtensions.cs, HealthProbeFilter.cs   Native tracing and metrics, OTLP export, health endpoints
├── Logging/            SerilogLogger (main and audit file sinks), ISendEmail
├── Persistence/        BaseDbContext, EntityFrameworkUnitOfWork, event dispatchers and the audit handler
├── Requests/           Paginated request and response
└── Security/           ValidateCaptchaAttribute (reCAPTCHA Enterprise, Production only)
GMForce.Bricks.Tests/   Fixtures mirroring the library folders, with Sources/ and Outcomes/ beside them,
                        Arrangement/ (builders, code books, stubs) and the ShouldEqual comparison in Comparison/.
                        Collaborators are faked with FakeItEasy.
```

How a consumer runs an API:

```csharp
new ApiRunner()
    .ConfigureContainer((builder, container) => ...)   // Autofac; every component gets AutofacExceptionMiddleware
    .ConfigureServices(builder =>
    {
        builder.Services.AddMvc(filters, converters, assemblies);
        builder.Services.AddOpenApi(settings.ApiDetails.Version, options => options.DescribeWith(settings));
    })
    .ConfigureApplication((builder, application) => application.MapApiDocumentation(settings.ApiDetails))
    .RunWith(options);
```

- **Validation**: `AddMvc` registers the validators of the given assemblies and `FluentValidationFilter`, which runs
  `ValidateAsync` (so `MustAsync` rules work) on every action argument with a validator and answers a 400
  `ValidationProblemDetails` with camelCase keys. FluentValidation.AspNetCore is not used: it is deprecated.
- **Errors**: problem details through `IProblemDetailsService`. A `ValidationException` thrown past the filter is a 400;
  anything else is a 500 whose detail shows only in Development, and outside Development the developer
  (`DeveloperContact`) is emailed through `ISendEmail`. A failed email is logged and never replaces the 500.
- **OpenAPI**: the consumer calls `AddOpenApi` itself, because the ASP.NET Core source generator adds XML comments only
  to calls in the project that makes them, and that project references `Microsoft.AspNetCore.OpenApi` directly (its
  build targets enable the generator's interceptors). Documents are served at `/swagger/{version}/swagger.json` and
  the Swagger UI at `/api`, outside Production.
- **Telemetry**: traces from the `Microsoft.AspNetCore` and `System.Net.Http` sources and the native ASP.NET Core,
  Kestrel, HttpClient and runtime meters; health probes are dropped from traces by `HealthProbeFilter`. OTLP export is
  on when `OTEL_EXPORTER_OTLP_ENDPOINT` is configured. `/health` and `/alive` are mapped in Development only.
- **Persistence**: `BaseDbContext.SaveChangesAsync` dispatches the domain events of saved `EntityDto` records, then
  publishes queued integration events. `TransactionFilter` saves after an action without exception, failure status
  or invalid model; `RollbackTransactionFilter` cancels saving on an invalid model.
- **Logging**: Serilog reads the host configuration; `LogPath` is required. The audit log holds only
  `AuditEventsHandler` entries.

## Editing

- Every public type and member is API of a published package. Renaming, removing or changing the behavior of one, or
  dropping a target framework, is a breaking change (`feat!:` / `fix!:`), released as a major version. Extension
  classes use C# 14 extension blocks under their existing class names, which keeps them binary compatible.
- Code and tests follow the `code-design`, `dotnet`, `testing` and `nunit` skills of the `conventions@toolkit` plugin.
  `.editorconfig` and the analyzers (every rule on, warnings as errors, banned symbols) enforce the style.
- `Directory.Build.props` below its project values, `Directory.Build.targets`, `.editorconfig` and `BannedSymbols*.txt`
  come from the toolkit template: change them there and run `/conventions:dotnet-build` here.
- Package versions live only in `Directory.Packages.props`.

## Code analysis

`Deployment/code-analysis.yml` only configures the shared template in
[toolkit `analysis/`](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md), which documents the tools, the
parameters and where results show. It runs daily when `main` changed and weekly when code changed in the last 7 days.
Change a tool or its version in toolkit, not here. Mutation testing there covers only code changed in the last 7 days
and code covered by changed tests; `dotnet stryker` in `GMForce.Bricks.Tests` runs it on the whole library. SonarQube
Cloud runs on `main` only.

## Releasing

Released through the toolkit `release/` tooling (github.com/typhoon41/toolkit), configured by `release.json` and
`Deployment/azure-pipelines.yml`. Commit and PR conventions and the version-bump flow are owned by the
`conventional-commits` and `toolkit-release` skills of the `conventions@toolkit` plugin; follow them instead of a copy
here. In short: bump `<Version>` in `GMForce.Bricks/GMForce.Bricks.csproj` through a PR; after approval the pipeline
publishes to nuget.org and creates the `v<version>` tag and GitHub release.
