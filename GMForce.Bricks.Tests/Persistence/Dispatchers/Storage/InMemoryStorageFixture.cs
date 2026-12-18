using GMForce.Bricks.Persistence.Dispatchers.Storage;

namespace GMForce.Bricks.Tests.Persistence.Dispatchers.Storage;

internal sealed class InMemoryStorageFixture
{
    [Test]
    public async Task DequeueInArrivalOrder()
    {
        var storage = await StorageHolding(EventNames.Booked, EventNames.Cancelled);

        string[] dequeued = [(await storage.Dequeue(TestContext.CurrentContext.CancellationToken)).Name,
            (await storage.Dequeue(TestContext.CurrentContext.CancellationToken)).Name];

        dequeued.ShouldEqual([EventNames.Booked, EventNames.Cancelled]);
    }

    [Test]
    public async Task ReadAllInArrivalOrder()
    {
        var storage = await StorageHolding(EventNames.Booked, EventNames.Cancelled);

        var read = await storage.ReadAll(TestContext.CurrentContext.CancellationToken).Take(2).Select(message => message.Name)
            .ToListAsync(TestContext.CurrentContext.CancellationToken);

        read.ShouldEqual([EventNames.Booked, EventNames.Cancelled]);
    }

    private static async Task<InMemoryStorage> StorageHolding(params string[] eventNames)
    {
        var storage = new InMemoryStorage();
        foreach (var eventName in eventNames)
        {
            await storage.Enqueue(new TestDomainEvent(eventName), TestContext.CurrentContext.CancellationToken);
        }

        return storage;
    }
}
