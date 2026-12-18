using GMForce.Bricks.Security;
using GMForce.Bricks.Tests.Security.Sources;

namespace GMForce.Bricks.Tests.Security;

internal sealed class ResponseFixture
{
    [TestCaseSource(typeof(AssessmentSource), nameof(AssessmentSource.Cases))]
    public void RejectInvalidLowScoringToken(AssessmentData row)
    {
        var response = new Response
        {
            TokenProperties = new ResponseToken { Valid = row.TokenValid },
            RiskAnalysis = new ResponseAnalysis { Score = row.Score }
        };

        response.Invalid(Scores.AtThreshold).ShouldEqual(row.ExpectedInvalid);
    }

    [TestCaseSource(typeof(InvalidReasonSource), nameof(InvalidReasonSource.Cases))]
    public void ExplainRejection(InvalidReasonData row) => row.Response.InvalidReason.ShouldEqual(row.Expected);
}
