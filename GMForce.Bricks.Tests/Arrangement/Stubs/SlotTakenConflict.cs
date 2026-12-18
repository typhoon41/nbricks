using GMForce.NDDD.Concepts;

namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed class SlotTakenConflict() : DomainConflictException("The slot is already taken.");
