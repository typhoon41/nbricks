using System.Linq.Expressions;

namespace GMForce.Bricks.Tests.Initialization.Http.Sources;

internal static class PropertyNameSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new PropertyNameData(typeof(BookingRequest).GetProperty(nameof(BookingRequest.Email)), null, "email"))
            .SetArgDisplayNames("memberOnly"),
        new TestCaseData(new PropertyNameData(null, (Expression<Func<BookingRequest, string>>)(request => request.Name), "name"))
            .SetArgDisplayNames("expression"),
        new TestCaseData(new PropertyNameData(null, (Expression<Func<GreetingCard, string>>)(card => card.Greeting.Value),
            "greeting.Value")).SetArgDisplayNames("nestedExpression"),
        new TestCaseData(new PropertyNameData(typeof(BookingRequest).GetProperty(nameof(BookingRequest.Name)),
            (Expression<Func<BookingRequest, BookingRequest>>)(request => request), "name")).SetArgDisplayNames("expressionWithoutMember"),
        new TestCaseData(new PropertyNameData(null, null, string.Empty)).SetArgDisplayNames("nothing"),
    ];
}
