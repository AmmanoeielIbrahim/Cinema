using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(e => e.FirstName).NotNull().NotEmpty().MinimumLength(2).MaximumLength(50);
            RuleFor(e => e.LastName).NotNull().NotEmpty().MinimumLength(2).MaximumLength(50);
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(e => e.PhoneNumber).NotNull().NotEmpty().Matches(@"^01[0125][0-9]{8}$")
               .WithMessage("Invalid Egyptian phone number.");

            RuleFor(e => e.BirthDate).Must(IsOlderThen12)
                .WithMessage("He cannot create an account unless he is over 12 years old.");

            RuleFor(e => e.Password).NotNull().NotEmpty().Equal(e => e.PasswordConfirm)
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
            .Must(HasLowercase).WithMessage("Password must contain at least one lowercase letter (a-z).")
            .Must(HasUppercase).WithMessage("Password must contain at least one uppercase letter (A-Z).")
            .Must(HasDigit).WithMessage("Password must contain at least one digit (0-9).")
            .Must(HasSpecialCharacter).WithMessage("Password must contain at least one special character (e.g. @, #, $, !).");
        }

        private bool IsOlderThen12(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - date.Year;
            return age >= 12;
        }

        private bool HasLowercase(string password) => password.Any(char.IsAsciiLetterLower);

        private bool HasUppercase(string password) => password.Any(char.IsAsciiLetterUpper);

        private bool HasDigit(string password) => password.Any(char.IsAsciiDigit);

        private bool HasSpecialCharacter(string password) => password.Any(c => !char.IsAsciiLetterOrDigit(c));
    }
}