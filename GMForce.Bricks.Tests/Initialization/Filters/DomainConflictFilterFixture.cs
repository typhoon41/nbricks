using GMForce.Bricks.Initialization.Exceptions;
using GMForce.Bricks.Initialization.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using NUnit.Framework;
using Shouldly;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class DomainConflictFilterFixture
{
    private readonly DomainConflictFilter _filter = new();

    [Test]
    public void DomainConflictAnswersConflict()
    {
        var context = ContextFailedWith(new SlotTakenException());

        _filter.OnException(context);

        (context.ExceptionHandled, context.Result?.GetType()).ShouldBe((true, typeof(ConflictResult)));
    }

    [Test]
    public void OtherExceptionIsLeftUnhandled()
    {
        var context = ContextFailedWith(new InvalidOperationException("Unexpected"));

        _filter.OnException(context);

        (context.ExceptionHandled, context.Result?.GetType()).ShouldBe((false, null));
    }

    private static ExceptionContext ContextFailedWith(Exception exception) =>
        new(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), [])
        {
            Exception = exception
        };

    private sealed class SlotTakenException() : DomainConflictException("The slot is already taken.");
}
