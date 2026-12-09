using Cinema.Shared.Dtos.Seat;
using FluentValidation;

namespace Cinema.Shared.Validators.Seat
{
    public class UpdateSeatRequestValidator : AbstractValidator<UpdateSeatRequest>
    {
        public UpdateSeatRequestValidator()
        {
            RuleFor(e => e.RowLabel).NotNull().NotEmpty().MaximumLength(15);
            RuleFor(e => e.SeatNumber).NotNull().NotNull().GreaterThan(0);
        }
    }
}