using Cinema.Shared.Dtos.Hall;
using FluentValidation;

namespace Cinema.Shared.Validators.Hall
{
    public class CreateHallRequestValidator : AbstractValidator<CreateHallRequest>
    {
        public CreateHallRequestValidator()
        {
            RuleFor(e => e.Capacity).GreaterThan(0);
            RuleFor(e => e.Name).NotNull().NotEmpty().MaximumLength(50);
            RuleFor(e => e.Type).IsInEnum();
        }
    }
}