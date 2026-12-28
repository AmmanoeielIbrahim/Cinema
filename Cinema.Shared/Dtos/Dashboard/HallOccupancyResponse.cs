namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record HallOccupancyResponse(
        Guid HallId,
        string HallName,
        int ShowtimesCount,
        int TotalCapacity,
        int TicketsSold,
        double OccupancyPercent);
}
