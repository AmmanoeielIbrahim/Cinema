using Cinema.Shared.Enums;

namespace Cinema.Services.Implementation
{
    public class CleanupJobService(IUnitOfWork _unitOfWork, IRefreshTokenRepo _refreshTokenRepo) : ICleanupJobService
    {
        public async Task CleanupExpiredBookingsAsync(CancellationToken cancellationToken = default)
        {
            var expiredBookings = (await _unitOfWork.GetGenericRepo<Booking>()
                .GetAllAsync(new ExpiredPendingBookingsSpecification(DateTime.UtcNow), withTracking: true, cancellationToken))
                .ToList();

            if (expiredBookings.Count == 0)
                return;

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();

            foreach (var booking in expiredBookings)
            {
                booking.Status = BookingStatus.Expired;

                foreach (var payment in booking.Payments.Where(p => p.Status == PaymentStatus.Pending))
                    payment.Status = PaymentStatus.Cancelled;

                foreach (var ticket in booking.Tickets.ToList())
                    ticketRepo.Delete(ticket);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public Task CleanupExpiredRefreshTokensAsync(CancellationToken cancellationToken = default)
            => _refreshTokenRepo.DeleteExpiredAsync(cancellationToken);
    }
}