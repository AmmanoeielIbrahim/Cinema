namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record PeakShowtimeResponse(
        Guid ShowtimeId,
        string MovieTitle,
        string HallName,
        DateTime StartTime,
        int TicketsSold,
        int Capacity,
        double OccupancyPercent);
}