using Cinema.Shared.Dtos.Showtime;
using FluentValidation;

namespace Cinema.Shared.Validators.Showtime
{
    public class ShowtimeFilterValidator : AbstractValidator<ShowtimeFilter>
    {
        public ShowtimeFilterValidator()
        {
            RuleFor(e => e.MaximumPrice).GreaterThanOrEqualTo(0m);
            RuleFor(e => e.PageIndex).GreaterThanOrEqualTo(1);
            RuleFor(e => e.StartTime).GreaterThanOrEqualTo(_ => DateTime.UtcNow).When(e => e.StartTime.HasValue);
            RuleFor(e => e.MovieName).MaximumLength(100);
        }
    }
}