using Cinema.Shared.Dtos.Seat;
using FluentValidation;

namespace Cinema.Shared.Validators.Seat
{
    public class CreateSeatRequestValidator : AbstractValidator<CreateSeatRequest>
    {
        public CreateSeatRequestValidator()
        {
            RuleFor(e => e.NumberOfSeats).NotNull().NotEmpty().InclusiveBetween(1, 50);
            RuleFor(e => e.RowLabel).NotNull().NotEmpty().MaximumLength(15);
            RuleFor(e => e.StartFrom).NotNull().NotNull().GreaterThan(0);
        }
    }
}