using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Seat
{
    public sealed record CreateSeatRequest(
        string RowLabel,
        int StartFrom,
        int NumberOfSeats,
        SeatType Type,
        Guid HallId);
}