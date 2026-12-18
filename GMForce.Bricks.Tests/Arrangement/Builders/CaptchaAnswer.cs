using System.Text.Json;
using GMForce.Bricks.Security;

namespace GMForce.Bricks.Tests.Arrangement.Builders;

/// <summary>The JSON reCAPTCHA Enterprise answers an assessment with.</summary>
internal static class CaptchaAnswer
{
    internal static string Json(bool valid, double score) => JsonSerializer.Serialize(new Response
    {
        TokenProperties = new ResponseToken { Valid = valid },
        RiskAnalysis = new ResponseAnalysis { Score = score }
    }, JsonSerializerOptions.Web);
}
