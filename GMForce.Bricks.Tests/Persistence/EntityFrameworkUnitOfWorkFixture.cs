using GMForce.Bricks.Persistence;
using GMForce.Bricks.Tests.Persistence.Outcomes;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Bricks.Tests.Persistence;

internal sealed class EntityFrameworkUnitOfWorkFixture
{
    [Test]
    public async Task SaveTrackedChanges()
    {
        await using var context = TestDbContext.InMemory();
        var unitOfWork = new EntityFrameworkUnitOfWork<TestDbContext>(context, NullLogger<EntityFrameworkUnitOfWork<TestDbContext>>.Instance);
        _ = context.Entities.Add(TestEntity.Raising());

        var changes = await unitOfWork.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        new SaveOutcome(changes, context.Entities.Count()).ShouldEqual(new SaveOutcome(1, 1));
    }

    [Test]
    public async Task SaveNothingAfterCancelling()
    {
        await using var context = TestDbContext.InMemory();
        var unitOfWork = new EntityFrameworkUnitOfWork<TestDbContext>(context, NullLogger<EntityFrameworkUnitOfWork<TestDbContext>>.Instance);
        _ = context.Entities.Add(TestEntity.Raising());
        unitOfWork.CancelSaving();

        var changes = await unitOfWork.SaveChangesAsync(TestContext.CurrentContext.CancellationToken);

        new SaveOutcome(changes, context.Entities.Count()).ShouldEqual(new SaveOutcome(0, 0));
    }
}
