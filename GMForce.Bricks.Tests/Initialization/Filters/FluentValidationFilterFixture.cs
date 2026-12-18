using FluentValidation;
using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Initialization.Http;
using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;
using GMForce.Bricks.Tests.Initialization.Filters.Sources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class FluentValidationFilterFixture
{
    private const string ArgumentName = "request";

    [TestCaseSource(typeof(BookingValidationSource), nameof(BookingValidationSource.Cases))]
    public async Task AnswerInvalidArgumentsWithBadRequest(BookingValidationData row)
    {
        var context = new ActionExecutingContextBuilder().WithServices(Services()).WithArgument(ArgumentName, row.Request).Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await new FluentValidationFilter().OnActionExecutionAsync(context, next);

        ValidationOutcome.Of(context, next).ShouldEqual(row.Expected);
    }

    [Test]
    public async Task PassArgumentsWithoutValidator()
    {
        var context = new ActionExecutingContextBuilder().WithServices(Services()).WithArgument(ArgumentName, Greeting.Hello).Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await new FluentValidationFilter().OnActionExecutionAsync(context, next);

        ValidationOutcome.Of(context, next).ShouldEqual(ValidationOutcome.Passed);
    }

    [Test]
    public async Task SkipMissingArguments()
    {
        var context = new ActionExecutingContextBuilder().WithServices(Services()).WithArgument(ArgumentName, null).Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await new FluentValidationFilter().OnActionExecutionAsync(context, next);

        ValidationOutcome.Of(context, next).ShouldEqual(ValidationOutcome.Passed);
    }

    private static ServiceProvider Services()
    {
        var services = new ServiceCollection().AddScoped<IValidator<BookingRequest>, BookingRequestValidator>();
        _ = services.Configure<ApiBehaviorOptions>(options => options.FluentValidationBehavior());
        return services.BuildServiceProvider();
    }
}
