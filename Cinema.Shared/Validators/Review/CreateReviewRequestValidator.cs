using Cinema.Shared.Dtos.Review;
using FluentValidation;

namespace Cinema.Shared.Validators.Review
{
    public class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
    {
        public CreateReviewRequestValidator()
        {
            RuleFor(e => e.Comment).MinimumLength(1).MaximumLength(500);
            RuleFor(e => e.Rating).InclusiveBetween(0, 10);
            RuleFor(e => e.MovieId).NotEmpty();
        }
    }
}