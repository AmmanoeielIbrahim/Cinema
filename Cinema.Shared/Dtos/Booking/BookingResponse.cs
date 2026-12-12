using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Booking
{
    public record BookingResponse
    {
        public Guid Id { get; init; }
        public Guid ShowtimeId { get; init; }
        public string MovieTitle { get; init; } = string.Empty;
        public string HallName { get; init; } = string.Empty;
        public DateTime ShowtimeStartTime { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime ExpiresAt { get; init; }
        public BookingStatus Status { get; init; }
        public decimal TotalPrice { get; init; }
        public ICollection<TicketResponse> Tickets { get; init; } = [];
    }
}