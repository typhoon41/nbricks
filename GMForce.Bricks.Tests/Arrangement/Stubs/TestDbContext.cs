using System.Reflection;
using GMForce.Bricks.Persistence;
using GMForce.Bricks.Persistence.Dispatchers;
using Microsoft.EntityFrameworkCore;

namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed class TestDbContext(IDispatchEvents eventsDispatcher, IStoreEvents eventsStore, DbContextOptions<TestDbContext> options)
    : BaseDbContext(eventsDispatcher, eventsStore, options)
{
    internal DbSet<TestEntity> Entities => Set<TestEntity>();

    protected override Assembly CurrentAssembly => typeof(TestDbContext).Assembly;

    /// <summary>A context over its own in-memory database, so parallel tests never share rows.</summary>
    internal static TestDbContext InMemory(IDispatchEvents eventsDispatcher, IStoreEvents eventsStore) =>
        new(eventsDispatcher, eventsStore, new DbContextOptionsBuilder<TestDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    internal static TestDbContext InMemory() => InMemory(new NoEventsDispatcher(), new EventsStore(new NoEventsDispatcher()));
}
