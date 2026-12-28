using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Booking
{
    public sealed record BookingResponse(
        Guid Id,
        Guid ShowtimeId,
        string MovieTitle,
        string HallName,
        DateTime ShowtimeStartTime,
        DateTime CreatedAt,
        DateTime ExpiresAt,
        BookingStatus Status,
        decimal TotalPrice,
        IReadOnlyCollection<TicketResponse> Tickets);
}