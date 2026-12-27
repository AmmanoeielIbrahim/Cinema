using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Booking
{
    public record TicketResponse
    {
        public Guid Id { get; init; }
        public Guid SeatId { get; init; }
        public string RowLabel { get; init; } = string.Empty;
        public int SeatNumber { get; init; }
        public SeatType SeatType { get; init; }
        public decimal Price { get; init; }
        public DateTime? UsedAt { get; init; }
    }
}