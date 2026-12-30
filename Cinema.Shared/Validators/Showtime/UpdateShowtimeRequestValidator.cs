using Cinema.Shared.Dtos.Showtime;
using FluentValidation;

namespace Cinema.Shared.Validators.Showtime
{
    public class UpdateShowtimeRequestValidator : AbstractValidator<UpdateShowtimeRequest>
    {
        public UpdateShowtimeRequestValidator()
        {
            RuleFor(e => e.Price).InclusiveBetween(100m, 999.99m);
            RuleFor(e => e.HallId).NotEmpty();
            RuleFor(e => e.StartTime).Must(BeAValidStartTime)
                .WithMessage("Start time must be at least 12 hours from now.");
        }

        private bool BeAValidStartTime(DateTime startTime)
        => DateTime.UtcNow.AddHours(12) <= startTime;
    }
}