using FluentValidation;
using FluentValidation.Results;
using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Tests.Initialization.Exceptions.Outcomes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Initialization.Exceptions;

internal sealed class ValidationExceptionHandlerFixture
{
    [Test]
    public async Task AnswerValidationFailuresWithBadRequest()
    {
        var context = new ExceptionContextBuilder().Build();
        var exception = new ValidationException([
            new ValidationFailure("name", BookingRequestValidator.NameRequired),
            new ValidationFailure("email", BookingRequestValidator.EmailTaken),
            new ValidationFailure("email", "Email is too long.")
        ]);

        var handled = await Handler(context).TryHandleAsync(context, exception, TestContext.CurrentContext.CancellationToken);

        ProblemOutcome.Of(handled, context).ShouldEqual(ProblemOutcome.Invalid($"name: {BookingRequestValidator.NameRequired}",
            $"email: {BookingRequestValidator.EmailTaken}", "email: Email is too long."));
    }

    [Test]
    public async Task LeaveOtherExceptionsUnhandled()
    {
        var context = new ExceptionContextBuilder().Build();

        var handled = await Handler(context).TryHandleAsync(context, new InvalidOperationException(),
            TestContext.CurrentContext.CancellationToken);

        ProblemOutcome.Of(handled, context).ShouldEqual(ProblemOutcome.Passed);
    }

    private static ValidationExceptionHandler Handler(HttpContext context) =>
        new(context.RequestServices.GetRequiredService<IProblemDetailsService>(), NullLogger<ValidationExceptionHandler>.Instance);
}
