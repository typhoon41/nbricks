using GMForce.NDDD.Contracts;

namespace GMForce.Bricks.Persistence.Dispatchers.Storage;

public interface IHoldDispatcherStorage
{
    Task Enqueue(IDomainEvent message, CancellationToken cancellationToken = default);
    Task<IDomainEvent> Dequeue(CancellationToken cancellationToken = default);
    IAsyncEnumerable<IDomainEvent> ReadAll(CancellationToken cancellationToken = default);
}
