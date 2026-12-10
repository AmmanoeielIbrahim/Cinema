using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Seat
{
    public record CreateSeatRequest
    {
        public string RowLabel { get; init; } = string.Empty;
        public int StartFrom { get; init; }
        public int NumberOfSeats { get; init; }
        public SeatType Type { get; init; }
        public Guid HallId { get; init; }
    }
}