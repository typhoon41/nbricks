namespace GMForce.Bricks.Tests.Arrangement.Fakes;

internal sealed class RecordingUnitOfWork : IUnitOfWork
{
    internal int Saves { get; private set; }
    internal bool SavingCancelled { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        Saves++;
        return Task.FromResult(0);
    }

    public void CancelSaving() => SavingCancelled = true;
}
