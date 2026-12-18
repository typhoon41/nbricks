using System.Net;
using GMForce.Bricks.Tests.Initialization.Documentation.Outcomes;
using Microsoft.Extensions.Hosting;

namespace GMForce.Bricks.Tests.Initialization.Documentation.Sources;

internal static class DocumentationEnvironmentSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new DocumentationEnvironmentData(Environments.Development, DocumentOutcome.Served)).SetArgDisplayNames("development"),
        new TestCaseData(new DocumentationEnvironmentData(Environments.Staging, DocumentOutcome.Served)).SetArgDisplayNames("staging"),
        new TestCaseData(new DocumentationEnvironmentData(Environments.Production, DocumentOutcome.Missing)).SetArgDisplayNames("production"),
    ];

    public static IEnumerable<TestCaseData> Interfaces =>
    [
        new TestCaseData(new SwaggerInterfaceData(Environments.Development, HttpStatusCode.OK)).SetArgDisplayNames("development"),
        new TestCaseData(new SwaggerInterfaceData(Environments.Production, HttpStatusCode.NotFound)).SetArgDisplayNames("production"),
    ];
}
