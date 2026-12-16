using Cinema.Shared.Dtos.Review;
using FluentValidation;

namespace Cinema.Shared.Validators.Review
{
    public class UpdateReviewRequestValidator : AbstractValidator<UpdateReviewRequest>
    {
        public UpdateReviewRequestValidator()
        {
            RuleFor(e => e.Comment).MinimumLength(1).MaximumLength(300);
            RuleFor(e => e.Rating).InclusiveBetween(0, 10);
        }
    }
}