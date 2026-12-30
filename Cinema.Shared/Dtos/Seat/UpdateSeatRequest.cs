using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Seat
{
    public sealed record UpdateSeatRequest(string RowLabel, int SeatNumber, SeatType Type);
}