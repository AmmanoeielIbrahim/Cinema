using Cinema.Shared.Dtos.Movie;

namespace Cinema.Shared.Dtos.Dashboard
{
    public record MovieDashboardResponse
    {
        public MovieResponse Movie { get; init; } = default!;
        public int TicketsSold { get; init; }
        public decimal TotalRevenue { get; init; }
    }
}