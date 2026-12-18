namespace GMForce.Bricks.Tests.Persistence;

internal sealed class BaseDbContextFixture
{
    [Test]
    public async Task DispatchRaisedEventsInOrder()
    {
        var dispatcher = new RecordingEventsDispatcher();
        await using var context = TestDbContext.InMemory(dispatcher, new RecordingEventsStore());
        _ = context.Entities.Add(TestEntity.Raising(EventNames.Booked, EventNames.Cancelled));

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        dispatcher.Dispatched.ShouldEqual([EventNames.Booked, EventNames.Cancelled]);
    }

    [Test]
    public async Task DispatchSavedEventsOnlyOnce()
    {
        var dispatcher = new RecordingEventsDispatcher();
        await using var context = TestDbContext.InMemory(dispatcher, new RecordingEventsStore());
        _ = context.Entities.Add(TestEntity.Raising(EventNames.Booked));
        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        dispatcher.Dispatched.ShouldEqual([EventNames.Booked]);
    }

    [Test]
    public async Task PublishIntegrationEventsOnEverySave()
    {
        var store = new RecordingEventsStore();
        await using var context = TestDbContext.InMemory(new RecordingEventsDispatcher(), store);

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        store.Publications.ShouldEqual(1);
    }

    [Test]
    public void MapEveryPersistenceRecord()
    {
        using var context = TestDbContext.InMemory();

        var mapped = context.Model.FindEntityType(typeof(UnlistedEntity)) is not null;

        mapped.ShouldEqual(true);
    }
}
