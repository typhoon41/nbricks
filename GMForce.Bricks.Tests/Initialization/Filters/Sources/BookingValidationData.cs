using GMForce.Bricks.Tests.Initialization.Filters.Outcomes;

namespace GMForce.Bricks.Tests.Initialization.Filters.Sources;

internal sealed record BookingValidationData(BookingRequest Request, ValidationOutcome Expected);
