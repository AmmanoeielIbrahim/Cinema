using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class VerfiedAccountRequestValidator : AbstractValidator<VerfiedAccountRequest>
    {
        public VerfiedAccountRequestValidator()
        {
            RuleFor(e => e.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(e => e.OTP).NotEmpty().Matches(@"^\d{6}$").WithMessage("OTP must be 6 digits.");
        }
    }
}
