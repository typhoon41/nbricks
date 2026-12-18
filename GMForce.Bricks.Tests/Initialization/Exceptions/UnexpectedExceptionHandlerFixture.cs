using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;
using GMForce.Bricks.Tests.Initialization.Exceptions.Sources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Initialization.Exceptions;

internal sealed class UnexpectedExceptionHandlerFixture
{
    private const string Message = "The database is unreachable.";

    [TestCaseSource(typeof(EnvironmentSource), nameof(EnvironmentSource.Cases))]
    public async Task AnswerServerErrorPerEnvironment(EnvironmentData row)
    {
        var emailSender = new RecordingEmailSender();
        var context = new ExceptionContextBuilder().WithEnvironment(row.Environment).WithEmailSender(emailSender).Build();

        var handled = await Handler(context, row.Environment).TryHandleAsync(context, new InvalidOperationException(Message),
            TestContext.CurrentContext.CancellationToken);

        new NotifiedProblem(ProblemOutcome.Of(handled, context), emailSender.Recipients).ShouldEqual(row.Expected);
    }

    [Test]
    public async Task KeepServerErrorWhenNotificationFails()
    {
        var context = new ExceptionContextBuilder().WithEmailSender(new FailingEmailSender()).Build();

        var handled = await Handler(context, TestEnvironment.Production).TryHandleAsync(context, new InvalidOperationException(Message),
            TestContext.CurrentContext.CancellationToken);

        ProblemOutcome.Of(handled, context).ShouldEqual(ProblemOutcome.Unexpected(string.Empty));
    }

    private static UnexpectedExceptionHandler Handler(HttpContext context, TestEnvironment environment) =>
        new(context.RequestServices.GetRequiredService<IProblemDetailsService>(), environment,
            NullLogger<UnexpectedExceptionHandler>.Instance);
}
