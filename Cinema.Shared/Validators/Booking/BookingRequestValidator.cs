using Cinema.Shared.Dtos.Booking;
using FluentValidation;

namespace Cinema.Shared.Validators.Booking
{
    public class BookingRequestValidator : AbstractValidator<BookingRequest>
    {
        public BookingRequestValidator()
        {
            RuleFor(e => e.ShowtimeId)
                .NotEmpty().WithMessage("Showtime ID is required.");

            RuleFor(e => e.SeatIds)
                .NotNull().WithMessage("Seat IDs are required.")
                .NotEmpty().WithMessage("At least one seat must be selected.")
                .Must(ids => ids.All(id => id != Guid.Empty))
                .WithMessage("Seat IDs cannot contain empty values.")
                .Must(ids => ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate seat IDs are not allowed.");
        }
    }
}
