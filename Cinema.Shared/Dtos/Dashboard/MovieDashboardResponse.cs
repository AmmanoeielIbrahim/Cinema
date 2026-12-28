using Cinema.Shared.Dtos.Movie;

namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record MovieDashboardResponse(MovieResponse Movie, int TicketsSold, decimal TotalRevenue);
}