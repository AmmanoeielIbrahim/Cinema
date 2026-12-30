using Cinema.Shared.Dtos.Hall;
using Cinema.Shared.Dtos.Movie;

namespace Cinema.Shared.Dtos.Showtime
{
    public sealed record ShowtimeResponse(
        Guid Id,
        DateTime StartTime,
        int Duration,
        decimal Price,
        MovieResponse Movie,
        HallResponse Hall);
}