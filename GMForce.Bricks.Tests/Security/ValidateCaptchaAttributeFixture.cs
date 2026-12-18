using GMForce.Bricks.Security;
using GMForce.Bricks.Tests.Security.Outcomes;
using GMForce.Bricks.Tests.Security.Sources;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Security;

internal sealed class ValidateCaptchaAttributeFixture
{
    private static CaptchaSettings Settings => new() { ClientKey = "site-key", ApiKey = "api-key", ProjectName = "salon" };

    [Test]
    public async Task SkipValidationOutsideProduction()
    {
        var factory = A.Fake<IHttpClientFactory>();
        var context = new ActionExecutingContextBuilder().Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await Filter(factory, Environments.Development, Settings).OnActionExecutionAsync(context, next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(CaptchaOutcome.Passed(clientsCreated: 0));
    }

    [TestCaseSource(typeof(MissingHeadersSource), nameof(MissingHeadersSource.Cases))]
    public async Task RejectMissingHeaders(Dictionary<string, string> headers)
    {
        var factory = A.Fake<IHttpClientFactory>();
        var context = new ActionExecutingContextBuilder().WithHeaders(headers).Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await Filter(factory, Environments.Production, Settings).OnActionExecutionAsync(context, next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(CaptchaOutcome.Rejected(clientsCreated: 0));
    }

    [TestCaseSource(typeof(GoogleAssessmentSource), nameof(GoogleAssessmentSource.Cases))]
    public async Task FollowGoogleAssessment(GoogleAssessmentData row)
    {
        using var handler = new FakeMessageHandler(CaptchaAnswer.Json(row.TokenValid, row.Score));
        using var client = new HttpClient(handler);
        var factory = FactoryOf(client);
        var context = new ActionExecutingContextBuilder().WithHeaders(CaptchaHeaders.Complete).Build();
        var next = A.Fake<ActionExecutionDelegate>();

        await Filter(factory, Environments.Production, Settings).OnActionExecutionAsync(context, next);

        CaptchaOutcome.Of(context, next, factory).ShouldEqual(row.Expected);
    }

    [Test]
    public async Task SendAssessmentToGoogle()
    {
        using var handler = new FakeMessageHandler(CaptchaAnswer.Json(true, Scores.AboveThreshold));
        using var client = new HttpClient(handler);
        var context = new ActionExecutingContextBuilder().WithHeaders(CaptchaHeaders.Complete).Build();

        await Filter(FactoryOf(client), Environments.Production, Settings with { Referrer = Addresses.Referrer })
            .OnActionExecutionAsync(context, A.Fake<ActionExecutionDelegate>());

        GoogleRequest.SentThrough(handler, client).ShouldEqual(GoogleRequest.Expected);
    }

    private static IHttpClientFactory FactoryOf(HttpClient client)
    {
        var factory = A.Fake<IHttpClientFactory>();
        _ = A.CallTo(() => factory.CreateClient(A<string>._)).Returns(client);
        return factory;
    }

    private static ValidateCaptchaAttribute Filter(IHttpClientFactory factory, string environmentName, CaptchaSettings settings) =>
        new(factory, settings, HostedEnvironment.Named(environmentName), NullLogger<ValidateCaptchaAttribute>.Instance);
}
