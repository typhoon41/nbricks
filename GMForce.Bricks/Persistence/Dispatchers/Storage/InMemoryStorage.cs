using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;
using GMForce.NDDD.Contracts;

namespace GMForce.Bricks.Persistence.Dispatchers.Storage;

[ExcludeFromCodeCoverage]
public class InMemoryStorage : IHoldDispatcherStorage
{
    private readonly Channel<IDomainEvent> _channel;

    public InMemoryStorage()
    {
        _channel = Channel.CreateUnbounded<IDomainEvent>();
    }

    public async Task Enqueue(IDomainEvent message, CancellationToken cancellationToken = default) =>
        await _channel.Writer.WriteAsync(message, cancellationToken);

    public async Task<IDomainEvent> Dequeue(CancellationToken cancellationToken = default) => await _channel.Reader.ReadAsync(cancellationToken);

    public IAsyncEnumerable<IDomainEvent> ReadAll(CancellationToken cancellationToken = default) => _channel.Reader.ReadAllAsync(cancellationToken);
}
