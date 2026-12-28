using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Movie
{
    public sealed record CreateMovieRequest(
        string Title,
        int DurationMinutes,
        Genre Genres,
        string? PromoUrl);
}