using GMForce.Bricks.Logging.Contracts;

namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class FailingEmailSender : ISendEmail
{
    public Task Send(string emailAddress, string title, string content) =>
        Task.FromException(new InvalidOperationException("SMTP authentication failed"));
}
