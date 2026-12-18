namespace GMForce.Bricks.Tests.Persistence.Sources;

internal static class AuditSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new AuditData(new AuditedEvent("User {Email} signed in", [Emails.Customer]),
            [$"Information: User {Emails.Customer} signed in"])).SetArgDisplayNames("audited"),
        new TestCaseData(new AuditData(new TestDomainEvent(EventNames.Booked), [])).SetArgDisplayNames("notAudited"),
    ];
}
