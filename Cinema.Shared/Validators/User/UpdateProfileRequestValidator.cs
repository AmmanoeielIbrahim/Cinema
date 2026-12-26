using Cinema.Shared.Dtos.User;
using FluentValidation;

namespace Cinema.Shared.Validators.User
{
    public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
    {
        public UpdateProfileRequestValidator()
        {
            RuleFor(e => e.FirstName).NotEmpty().MinimumLength(2).MaximumLength(50);
            RuleFor(e => e.LastName).NotEmpty().MinimumLength(2).MaximumLength(50);
            RuleFor(e => e.BirthDate).Must(IsOlderThan12)
                .WithMessage("User must be at least 12 years old.");
        }

        private bool IsOlderThan12(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - date.Year;
            if (date > today.AddYears(-age)) age--;
            return age >= 12;
        }
    }
}
