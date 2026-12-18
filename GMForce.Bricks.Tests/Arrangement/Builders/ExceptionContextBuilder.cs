using GMForce.Bricks.Configuration;
using GMForce.Bricks.Logging.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GMForce.Bricks.Tests.Arrangement.Builders;

/// <summary>A request that failed in the given environment, accepting JSON, with problem details services registered.</summary>
internal sealed class ExceptionContextBuilder
{
    private IWebHostEnvironment _environment = TestEnvironment.Production;
    private ISendEmail _emailSender = new RecordingEmailSender();

    internal ExceptionContextBuilder WithEnvironment(IWebHostEnvironment environment)
    {
        _environment = environment;
        return this;
    }

    internal ExceptionContextBuilder WithEmailSender(ISendEmail emailSender)
    {
        _emailSender = emailSender;
        return this;
    }

    internal DefaultHttpContext Build()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IHostEnvironment>(_environment)
            .AddSingleton(_emailSender)
            .AddSingleton(new DeveloperContact { Email = Emails.Developer });
        _ = services.AddProblemDetails();

        var context = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        context.Request.Path = Addresses.BookingsPath;
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();
        return context;
    }
}
