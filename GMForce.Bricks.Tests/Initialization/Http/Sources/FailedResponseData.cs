using System.Net;

namespace GMForce.Bricks.Tests.Initialization.Http.Sources;

internal sealed record FailedResponseData(HttpStatusCode Status, string Json, string Expected);
