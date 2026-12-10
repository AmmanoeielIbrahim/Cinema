using Cinema.Shared.Dtos.Hall;
using FluentValidation;

namespace Cinema.Shared.Validators.Hall
{
    public class UpdateHallRequestValidator : AbstractValidator<UpdateHallRequest>
    {
        public UpdateHallRequestValidator()
        {
            RuleFor(e => e.Capacity).NotNull().NotEmpty().GreaterThan(0);
            RuleFor(e => e.Name).NotNull().NotEmpty().MaximumLength(15);
        }
    }
}