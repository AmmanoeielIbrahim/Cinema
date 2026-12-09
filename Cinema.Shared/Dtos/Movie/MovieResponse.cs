using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Movie
{
    public record MovieResponse
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public int DurationMinutes { get; init; }
        public Genre Genres { get; init; }
        public double AvgRating { get; init; }
        public string? PosterUrl { get; init; }
        public string? PromoUrl { get; init; }
    }
}