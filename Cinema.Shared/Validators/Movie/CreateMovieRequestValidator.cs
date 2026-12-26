using Cinema.Shared.Dtos.Movie;
using FluentValidation;

namespace Cinema.Shared.Validators.Movie
{
    public class CreateMovieRequestValidator : AbstractValidator<CreateMovieRequest>
    {
        public CreateMovieRequestValidator()
        {
            RuleFor(e => e.Title).NotNull().NotEmpty().MaximumLength(100);
            RuleFor(e => e.DurationMinutes).InclusiveBetween(30, 300);
            RuleFor(e => e.PromoUrl)
                .MaximumLength(300)
                .Must(BeAValidYouTubeUrl)
                .When(e => !string.IsNullOrWhiteSpace(e.PromoUrl))
                .WithMessage("PromoUrl must be a valid YouTube link.");
        }

        private static bool BeAValidYouTubeUrl(string? url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                return false;

            var host = uri.Host.ToLowerInvariant();
            return host is "youtube.com" or "www.youtube.com" or "m.youtube.com" or "youtu.be";
        }
    }
}