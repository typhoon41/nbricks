using FluentValidation;

namespace GMForce.Bricks.Tests.Arrangement.Stubs;

/// <summary>One synchronous rule and one that needs I/O, which FluentValidation runs only through ValidateAsync.</summary>
internal sealed class BookingRequestValidator : AbstractValidator<BookingRequest>
{
    internal const string NameRequired = "Name is required.";
    internal const string EmailTaken = "Email is taken.";

    public BookingRequestValidator()
    {
        _ = RuleFor(request => request.Name).NotEmpty().WithMessage(NameRequired);
        _ = RuleFor(request => request.Email).MustAsync(IsFree).WithMessage(EmailTaken);
    }

    private static async Task<bool> IsFree(string email, CancellationToken cancellationToken)
    {
        await Task.Yield();
        return email != Emails.Taken;
    }
}
