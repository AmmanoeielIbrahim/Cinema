using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Seat
{
    public sealed record SeatResponse(
       Guid Id,
       string RowLabel,
       int SeatNumber,
       SeatType Type);
}