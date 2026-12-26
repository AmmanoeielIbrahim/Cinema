using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Movie
{
    public record CreateMovieRequest
    {
        public string Title { get; init; } = string.Empty;
        public int DurationMinutes { get; init; }
        public Genre Genres { get; init; }
        public string? PromoUrl { get; init; }
    }
}