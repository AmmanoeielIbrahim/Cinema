using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(e => e.RefreshToken).NotEmpty();
        }
    }
}
