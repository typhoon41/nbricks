using FakeItEasy;
using GMForce.Bricks.Configuration;
using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Logging.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;
using Shouldly;

namespace GMForce.Bricks.Tests.Initialization.Exceptions;

internal sealed class HandlingExtensionsFixture
{
    [Test]
    public async Task FailedDeveloperNotificationStillRespondsWithServerError()
    {
        var emailService = A.Fake<ISendEmail>();
        _ = A.CallTo(() => emailService.Send(A<string>._, A<string>._, A<string>._))
            .ThrowsAsync(new InvalidOperationException("SMTP authentication failed"));
        var context = ContextFailedWith(new InvalidOperationException("Booking failed"), emailService);

        await HandlingExtensions.HandleExceptionFrom(context);

        context.Response.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
    }

    private static DefaultHttpContext ContextFailedWith(Exception exception, ISendEmail emailService)
    {
        var environment = A.Fake<IHostEnvironment>();
        _ = A.CallTo(() => environment.EnvironmentName).Returns(Environments.Production);
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(environment)
            .AddSingleton(emailService)
            .AddSingleton(new DeveloperContact { Email = "developer@example.com" });
        _ = services.AddMvcCore();

        var context = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        context.Request.Headers.Accept = "application/json";
        context.Response.Body = new MemoryStream();
        context.Features.Set<IExceptionHandlerPathFeature>(new ExceptionHandlerFeature { Error = exception, Path = "/api/appointment" });
        return context;
    }
}
