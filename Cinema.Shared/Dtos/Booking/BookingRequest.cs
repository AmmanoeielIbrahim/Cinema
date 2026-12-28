namespace Cinema.Shared.Dtos.Booking
{
    public sealed record BookingRequest(Guid ShowtimeId, IReadOnlyCollection<Guid> SeatIds);
}