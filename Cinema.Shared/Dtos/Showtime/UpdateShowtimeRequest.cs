namespace Cinema.Shared.Dtos.Showtime
{
    public sealed record UpdateShowtimeRequest(DateTime StartTime, decimal Price, Guid HallId);
}