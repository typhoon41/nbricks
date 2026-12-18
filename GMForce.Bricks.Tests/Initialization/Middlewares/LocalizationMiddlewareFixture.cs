using System.Globalization;
using GMForce.Bricks.Initialization;
using GMForce.Bricks.Initialization.Middlewares;
using GMForce.Bricks.Tests.Initialization.Sources;
using Microsoft.AspNetCore.Http;

namespace GMForce.Bricks.Tests.Initialization.Middlewares;

internal sealed class LocalizationMiddlewareFixture
{
    [TestCaseSource(typeof(RequestedCultureSource), nameof(RequestedCultureSource.Cases))]
    public async Task RunRequestInAcceptedLanguage(RequestedCultureData row)
    {
        var cultureSeen = string.Empty;
        var middleware = new LocalizationMiddleware(_ =>
        {
            cultureSeen = CultureInfo.CurrentCulture.Name;
            return Task.CompletedTask;
        }, new CultureResolver([Cultures.Default, Cultures.Secondary]));
        var context = new DefaultHttpContext();
        context.Request.Headers.AcceptLanguage = row.Requested;

        await middleware.InvokeAsync(context);

        cultureSeen.ShouldEqual(row.Expected);
    }
}
