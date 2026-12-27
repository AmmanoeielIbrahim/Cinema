namespace Cinema.Core.Abstractions
{
    public interface ITicketRepo
    {
        Task<bool> TryCheckInAsync(Guid ticketId, DateTime usedAt, CancellationToken cancellationToken = default);

        Task<int> TryCheckInByBookingAsync(Guid bookingId, DateTime usedAt, CancellationToken cancellationToken = default);
    }
}
