using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class TicketRepo(ApplicationDbContext _dbContext) : ITicketRepo
    {
        public async Task<bool> TryCheckInAsync(Guid ticketId, DateTime usedAt, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _dbContext.Tickets
                .Where(t => t.Id == ticketId && t.UsedAt == null
                    && t.Booking.Status == BookingStatus.Completed)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(t => t.UsedAt, usedAt),
                    cancellationToken);
            return affectedRows == 1;
        }

        public async Task<int> TryCheckInByBookingAsync(Guid bookingId, DateTime usedAt, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Tickets
                .Where(t => t.BookingId == bookingId && t.UsedAt == null
                    && t.Booking.Status == BookingStatus.Completed)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(t => t.UsedAt, usedAt),
                    cancellationToken);
        }
    }
}