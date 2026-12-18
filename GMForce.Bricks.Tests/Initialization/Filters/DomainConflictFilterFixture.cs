using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;
using GMForce.Bricks.Tests.Initialization.Filters.Sources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class DomainConflictFilterFixture
{
    [TestCaseSource(typeof(ConflictSource), nameof(ConflictSource.Cases))]
    public void AnswerOnlyDomainConflicts(ConflictData row)
    {
        var context = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), [])
        {
            Exception = row.Exception
        };

        new DomainConflictFilter().OnException(context);

        ConflictOutcome.Of(context).ShouldEqual(row.Expected);
    }
}
