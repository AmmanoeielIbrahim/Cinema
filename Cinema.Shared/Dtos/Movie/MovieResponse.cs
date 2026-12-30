using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Movie
{
    public sealed record MovieResponse(
        Guid Id,
        string Title,
        int DurationMinutes,
        Genre Genres,
        double AvgRating,
        string? PosterUrl,
        string? PromoUrl);
}