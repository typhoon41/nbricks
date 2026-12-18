using GMForce.NDDD.Persistance;

namespace GMForce.Bricks.Tests.Arrangement.Stubs;

/// <summary>A persistence record no DbSet names: BaseDbContext still maps it, because it derives from EntityDto.</summary>
internal sealed record UnlistedEntity : EntityDto;
