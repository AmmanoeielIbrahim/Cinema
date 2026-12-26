using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class ForgetPasswordRequestValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordRequestValidator()
        {
            RuleFor(e => e.Email).NotEmpty().EmailAddress().MaximumLength(256);
        }
    }
}
