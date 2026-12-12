namespace Cinema.Shared.Dtos.Booking
{
    public record BookingRequest
    {
        public Guid ShowtimeId { get; init; }
        public ICollection<Guid> SeatIds { get; init; } = [];
    }
}
