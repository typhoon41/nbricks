using GMForce.Bricks.Tests.Persistence.Outcomes;

namespace GMForce.Bricks.Tests.Persistence;

internal sealed class BaseDbContextFixture
{
    [Test]
    public async Task DispatchRaisedEventsInOrder()
    {
        var dispatcher = A.Fake<IDispatchEvents>();
        await using var context = TestDbContext.InMemory(dispatcher, A.Fake<IStoreEvents>());
        _ = context.Entities.Add(TestEntity.Raising(EventNames.Booked, EventNames.Cancelled));

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        DispatchedEvents.By(dispatcher).ShouldEqual(new DispatchedEvents(EventNames.Booked, EventNames.Cancelled));
    }

    [Test]
    public async Task DispatchSavedEventsOnlyOnce()
    {
        var dispatcher = A.Fake<IDispatchEvents>();
        await using var context = TestDbContext.InMemory(dispatcher, A.Fake<IStoreEvents>());
        _ = context.Entities.Add(TestEntity.Raising(EventNames.Booked));
        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        DispatchedEvents.By(dispatcher).ShouldEqual(new DispatchedEvents(EventNames.Booked));
    }

    [Test]
    public async Task PublishIntegrationEventsOnEverySave()
    {
        var store = A.Fake<IStoreEvents>();
        await using var context = TestDbContext.InMemory(A.Fake<IDispatchEvents>(), store);

        _ = await context.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        A.CallTo(() => store.Publish()).MustHaveHappenedOnceExactly();
    }

    [Test]
    public void MapEveryPersistenceRecord()
    {
        using var context = TestDbContext.InMemory();

        var mapped = context.Model.FindEntityType(typeof(UnlistedEntity)) is not null;

        mapped.ShouldEqual(true);
    }
}
