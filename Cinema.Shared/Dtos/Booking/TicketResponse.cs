using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Booking
{
    public sealed record TicketResponse(
        Guid Id,
        Guid SeatId,
        string RowLabel,
        int SeatNumber,
        SeatType SeatType,
        decimal Price,
        DateTime? UsedAt);
}