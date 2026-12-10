using Cinema.Shared.Dtos.Showtime;
using FluentValidation;

namespace Cinema.Shared.Validators.Showtime
{
    public class CreateShowtimeRequestValidator : AbstractValidator<CreateShowtimeRequest>
    {
        public CreateShowtimeRequestValidator()
        {
            RuleFor(e => e.Price).NotNull().NotEmpty().GreaterThanOrEqualTo(100m);
            RuleFor(e => e.StartTime).NotNull().NotEmpty().Must(BeAValidStartTime)
                .WithMessage("Start time must be at least 12 hours from now.");
        }

        private bool BeAValidStartTime(DateTime startTime)
        => DateTime.UtcNow.AddHours(12) <= startTime;
    }
}