namespace Cinema.Shared.Dtos.Dashboard
{
    public sealed record CancellationsSummaryResponse(
        int TotalBookings,
        int CancelledCount,
        int RefundedCount,
        double CancellationRatePercent);
}