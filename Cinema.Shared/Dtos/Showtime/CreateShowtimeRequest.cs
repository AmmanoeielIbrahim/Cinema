namespace Cinema.Shared.Dtos.Showtime
{
    public sealed record CreateShowtimeRequest(
        DateTime StartTime,
        decimal Price,
        Guid MovieId,
        Guid HallId);
}