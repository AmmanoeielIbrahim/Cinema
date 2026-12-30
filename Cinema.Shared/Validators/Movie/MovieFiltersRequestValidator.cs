using Cinema.Shared.Dtos.Movie;
using FluentValidation;

namespace Cinema.Shared.Validators.Movie
{
    public class MovieFiltersRequestValidator : AbstractValidator<MovieFiltersRequest>
    {
        public MovieFiltersRequestValidator()
        {
            RuleFor(e => e.AvgRating).InclusiveBetween(0d, 10d);
            RuleFor(e => e.Max).InclusiveBetween(60, 300);
            RuleFor(e => e.Min).LessThanOrEqualTo(e => e.Max).GreaterThanOrEqualTo(60);
            RuleFor(e => e.PageIndex).GreaterThanOrEqualTo(0);
        }
    }
}