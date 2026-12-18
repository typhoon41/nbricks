using GMForce.Bricks.Security;
using GMForce.Bricks.Tests.Security.Outcomes;
using GMForce.Bricks.Tests.Security.Sources;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Security;

internal sealed class ValidateCaptchaAttributeFixture
{
    private static CaptchaSettings Settings => new() { ClientKey = "site-key", ApiKey = "api-key", ProjectName = "salon" };

    [Test]
    public async Task SkipValidationOutsideProduction()
    {
        using var factory = new SingleClientFactory(CaptchaAnswer.Json(false, Scores.BelowThreshold));
        var context = new ActionExecutingContextBuilder().Build();
        var next = new RecordingNext();

        await Filter(factory, TestEnvironment.Development, Settings).OnActionExecutionAsync(context, next.Next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(CaptchaOutcome.Passed(clientsCreated: 0));
    }

    [TestCaseSource(typeof(MissingHeadersSource), nameof(MissingHeadersSource.Cases))]
    public async Task RejectMissingHeaders(Dictionary<string, string> headers)
    {
        using var factory = new SingleClientFactory(CaptchaAnswer.Json(true, Scores.AboveThreshold));
        var context = new ActionExecutingContextBuilder().WithHeaders(headers).Build();
        var next = new RecordingNext();

        await Filter(factory, TestEnvironment.Production, Settings).OnActionExecutionAsync(context, next.Next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(CaptchaOutcome.Rejected(clientsCreated: 0));
    }

    [TestCaseSource(typeof(GoogleAssessmentSource), nameof(GoogleAssessmentSource.Cases))]
    public async Task FollowGoogleAssessment(GoogleAssessmentData row)
    {
        using var factory = new SingleClientFactory(CaptchaAnswer.Json(row.TokenValid, row.Score));
        var context = new ActionExecutingContextBuilder().WithHeaders(CaptchaHeaders.Complete).Build();
        var next = new RecordingNext();

        await Filter(factory, TestEnvironment.Production, Settings).OnActionExecutionAsync(context, next.Next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(row.Expected);
    }

    [Test]
    public async Task SendAssessmentToGoogle()
    {
        using var factory = new SingleClientFactory(CaptchaAnswer.Json(true, Scores.AboveThreshold));
        var context = new ActionExecutingContextBuilder().WithHeaders(CaptchaHeaders.Complete).Build();

        await Filter(factory, TestEnvironment.Production, Settings with { Referrer = Addresses.Referrer })
            .OnActionExecutionAsync(context, new RecordingNext().Next);

        GoogleRequest.SentThrough(factory).ShouldEqual(GoogleRequest.Expected);
    }

    private static ValidateCaptchaAttribute Filter(SingleClientFactory factory, IWebHostEnvironment environment, CaptchaSettings settings) =>
        new(factory, settings, environment, NullLogger<ValidateCaptchaAttribute>.Instance);
}
