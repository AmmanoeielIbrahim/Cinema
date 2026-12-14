namespace Cinema.Shared.Dtos.Dashboard
{
    public record DashboardOverviewResponse
    {
        public decimal TodayRevenue { get; init; }
        public decimal ThisMonthRevenue { get; init; }
        public int TodayTicketsSold { get; init; }
        public int ThisMonthTicketsSold { get; init; }
        public int TotalCustomers { get; init; }
        public int UpcomingShowtimes { get; init; }
    }
}