namespace Cinema.Shared.Dtos.Booking
{
    public sealed record RefundResponse(
        Guid BookingId,
        decimal OriginalAmount,
        int DeductionPercent,
        decimal RefundAmount,
        DateTimeOffset RefundedAt);
}