using GMForce.Bricks.Logging.Contracts;

namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class RecordingEmailSender : ISendEmail
{
    private readonly List<string> _recipients = [];

    internal IReadOnlyList<string> Recipients => _recipients;

    public Task Send(string emailAddress, string title, string content)
    {
        _recipients.Add(emailAddress);
        return Task.CompletedTask;
    }
}
