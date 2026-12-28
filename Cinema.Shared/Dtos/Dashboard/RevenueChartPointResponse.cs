namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record RevenueChartPointResponse(
        DateTime PeriodStart,
        decimal Revenue,
        int TicketsSold);
}