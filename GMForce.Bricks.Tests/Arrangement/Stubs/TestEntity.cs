using GMForce.NDDD.Persistance;

namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed record TestEntity : EntityDto
{
    internal static TestEntity Raising(params string[] eventNames)
    {
        var entity = new TestEntity { Id = Guid.NewGuid() };
        foreach (var eventName in eventNames)
        {
            entity.AddDomainEvent(new TestDomainEvent(eventName));
        }

        return entity;
    }
}
