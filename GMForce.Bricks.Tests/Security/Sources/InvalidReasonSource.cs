using GMForce.Bricks.Security;

namespace GMForce.Bricks.Tests.Security.Sources;

internal static class InvalidReasonSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new InvalidReasonData(new Response
        {
            TokenProperties = new ResponseToken { Valid = true },
            RiskAnalysis = new ResponseAnalysis { Reasons = ["AUTOMATION", "UNEXPECTED_ENVIRONMENT"] }
        }, "AUTOMATION,UNEXPECTED_ENVIRONMENT")).SetArgDisplayNames("validTokenRiskReasons"),
        new TestCaseData(new InvalidReasonData(new Response
        {
            TokenProperties = new ResponseToken { Valid = false, InvalidReason = "EXPIRED" }
        }, "EXPIRED")).SetArgDisplayNames("invalidTokenReason"),
    ];
}
