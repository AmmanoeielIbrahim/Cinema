using Cinema.Shared.Dtos.Seat;
using FluentValidation;

namespace Cinema.Shared.Validators.Seat
{
    public class CreateSeatRequestValidator : AbstractValidator<CreateSeatRequest>
    {
        public CreateSeatRequestValidator()
        {
            RuleFor(e => e.NumberOfSeats).InclusiveBetween(1, 50);
            RuleFor(e => e.RowLabel).NotNull().NotEmpty().MaximumLength(15);
            RuleFor(e => e.StartFrom).GreaterThan(0);
            RuleFor(e => e.Type).IsInEnum();
            RuleFor(e => e.HallId).NotEmpty();
        }
    }
}