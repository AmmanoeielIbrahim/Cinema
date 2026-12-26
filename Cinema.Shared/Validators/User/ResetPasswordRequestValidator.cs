using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
    {
        public ResetPasswordRequestValidator()
        {
            RuleFor(e => e.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(e => e.OTP).NotEmpty().Matches(@"^\d{6}$").WithMessage("OTP must be 6 digits.");
            RuleFor(e => e.NewPassword).NotEmpty()
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .Must(HasLowercase).WithMessage("Password must contain at least one lowercase letter (a-z).")
                .Must(HasUppercase).WithMessage("Password must contain at least one uppercase letter (A-Z).")
                .Must(HasDigit).WithMessage("Password must contain at least one digit (0-9).")
                .Must(HasSpecialCharacter).WithMessage("Password must contain at least one special character (e.g. @, #, $, !).");
        }

        private bool HasLowercase(string password) => password.Any(char.IsAsciiLetterLower);

        private bool HasUppercase(string password) => password.Any(char.IsAsciiLetterUpper);

        private bool HasDigit(string password) => password.Any(char.IsAsciiDigit);

        private bool HasSpecialCharacter(string password) => password.Any(c => !char.IsAsciiLetterOrDigit(c));
    }
}
