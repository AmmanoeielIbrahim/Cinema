using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Seat
{
    public record SeatResponse
    {
        public Guid Id { get; init; }
        public string RowLabel { get; init; } = string.Empty;
        public int SeatNumber { get; init; }
        public SeatType Type { get; init; }
    }
}