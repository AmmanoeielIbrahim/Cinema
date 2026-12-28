namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record DashboardOverviewResponse(
        decimal TodayRevenue,
        decimal ThisMonthRevenue,
        int TodayTicketsSold,
        int ThisMonthTicketsSold,
        int TotalCustomers,
        int UpcomingShowtimes);
}