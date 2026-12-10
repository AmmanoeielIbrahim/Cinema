using Cinema.Shared.Dtos.Movie;
using FluentValidation;

namespace Cinema.Shared.Validators.Movie
{
    public class UpdateMovieRequestValidator : AbstractValidator<UpdateMovieRequest>
    {
        public UpdateMovieRequestValidator()
        {
            RuleFor(e => e.Title).NotNull().NotEmpty().MaximumLength(50);
            RuleFor(e => e.DurationMinutes).NotNull().NotEmpty().InclusiveBetween(30, 150);
        }
    }
}