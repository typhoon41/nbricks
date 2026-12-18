namespace GMForce.Bricks.Tests.Arrangement.Stubs;

internal sealed record BookingRequest(string Name, string Email)
{
    internal static BookingRequest Valid => new("Ana", Emails.Customer);
}
