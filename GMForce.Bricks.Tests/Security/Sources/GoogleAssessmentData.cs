using GMForce.Bricks.Tests.Security.Outcomes;

namespace GMForce.Bricks.Tests.Security.Sources;

internal sealed record GoogleAssessmentData(bool TokenValid, double Score, CaptchaOutcome Expected);
