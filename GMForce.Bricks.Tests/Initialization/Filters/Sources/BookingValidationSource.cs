using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

/// <summary>Keys are camelCased by the resolver the suite sets up, as AddMvc does in an API.</summary>
internal static class BookingValidationSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new BookingValidationData(BookingRequest.Valid, ValidationOutcome.Passed)).SetArgDisplayNames("valid"),
        new TestCaseData(new BookingValidationData(BookingRequest.Valid with { Name = string.Empty },
            ValidationOutcome.Rejected($"name: {BookingRequestValidator.NameRequired}"))).SetArgDisplayNames("synchronousRule"),
        new TestCaseData(new BookingValidationData(BookingRequest.Valid with { Email = Emails.Taken },
            ValidationOutcome.Rejected($"email: {BookingRequestValidator.EmailTaken}"))).SetArgDisplayNames("asynchronousRule"),
        new TestCaseData(new BookingValidationData(new BookingRequest(string.Empty, Emails.Taken),
            ValidationOutcome.Rejected($"name: {BookingRequestValidator.NameRequired}", $"email: {BookingRequestValidator.EmailTaken}")))
            .SetArgDisplayNames("bothRules"),
    ];
}
