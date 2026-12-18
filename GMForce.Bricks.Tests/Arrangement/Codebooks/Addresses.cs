namespace GMForce.Bricks.Tests.Arrangement.Codebooks;

internal static class Addresses
{
    internal const string Api = "http://test.example/api";
    internal const string BookingsPath = "/api/bookings";
    internal const string CaptchaAssessments = "https://recaptchaenterprise.googleapis.com/v1/projects/salon/assessments";
    internal static Uri Referrer => new("https://referrer.example/");
}
