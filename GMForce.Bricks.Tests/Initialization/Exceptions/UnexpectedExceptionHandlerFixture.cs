using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Logging.Contracts;
using GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;
using GMForce.Bricks.Tests.Initialization.Exceptions.Sources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Initialization.Exceptions;

internal sealed class UnexpectedExceptionHandlerFixture
{
    private const string Message = "The database is unreachable.";

    [TestCaseSource(typeof(EnvironmentSource), nameof(EnvironmentSource.Cases))]
    public async Task AnswerServerErrorPerEnvironment(EnvironmentData row)
    {
        var emailSender = A.Fake<ISendEmail>();
        var context = new ExceptionContextBuilder().WithEnvironment(row.EnvironmentName).WithEmailSender(emailSender).Build();

        var handled = await Handler(context).TryHandleAsync(context, new InvalidOperationException(Message),
            TestContext.CurrentContext.CancellationToken);

        NotifiedProblem.Of(ProblemOutcome.Of(handled, context), emailSender).ShouldEqual(row.Expected);
    }

    [Test]
    public async Task KeepServerErrorWhenNotificationFails()
    {
        var emailSender = A.Fake<ISendEmail>();
        _ = A.CallTo(emailSender).WithReturnType<Task>().ThrowsAsync(new InvalidOperationException("SMTP authentication failed"));
        var context = new ExceptionContextBuilder().WithEmailSender(emailSender).Build();

        var handled = await Handler(context).TryHandleAsync(context, new InvalidOperationException(Message),
            TestContext.CurrentContext.CancellationToken);

        ProblemOutcome.Of(handled, context).ShouldEqual(ProblemOutcome.Unexpected(string.Empty));
    }

    private static UnexpectedExceptionHandler Handler(HttpContext context) =>
        new(context.RequestServices.GetRequiredService<IProblemDetailsService>(),
            context.RequestServices.GetRequiredService<IHostEnvironment>(), NullLogger<UnexpectedExceptionHandler>.Instance);
}
