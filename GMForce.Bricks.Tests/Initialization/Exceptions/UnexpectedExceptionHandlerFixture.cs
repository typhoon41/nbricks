using FakeItEasy;
using GMForce.Bricks.Configuration;
using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Logging.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using Shouldly;

namespace GMForce.Bricks.Tests.Initialization.Exceptions;

internal sealed class UnexpectedExceptionHandlerFixture
{
    [Test]
    public async Task FailedDeveloperNotificationStillRespondsWithServerError()
    {
        var emailService = A.Fake<ISendEmail>();
        _ = A.CallTo(() => emailService.Send(A<string>._, A<string>._, A<string>._))
            .ThrowsAsync(new InvalidOperationException("SMTP authentication failed"));
        var services = Services(emailService);
        var handler = new UnexpectedExceptionHandler(services.GetRequiredService<IProblemDetailsService>(),
            services.GetRequiredService<IHostEnvironment>(), NullLogger<UnexpectedExceptionHandler>.Instance);
        var context = new DefaultHttpContext { RequestServices = services };
        context.Response.Body = new MemoryStream();

        _ = await handler.TryHandleAsync(context, new InvalidOperationException("Booking failed"), CancellationToken.None);

        context.Response.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
    }

    private static ServiceProvider Services(ISendEmail emailService)
    {
        var environment = A.Fake<IHostEnvironment>();
        _ = A.CallTo(() => environment.EnvironmentName).Returns(Environments.Production);
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(environment)
            .AddSingleton(emailService)
            .AddSingleton(new DeveloperContact { Email = "developer@example.com" });
        _ = services.AddProblemDetails();
        return services.BuildServiceProvider();
    }
}
