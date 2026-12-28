namespace Cinema.Shared.Dtos.Booking
{
    public sealed record UpdateBookingRequest(IReadOnlyCollection<Guid> SeatIds);
}
