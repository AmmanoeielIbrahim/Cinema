namespace Cinema.Services.Implementation
{
    public class CleanupJobService(
        IUnitOfWork _unitOfWork,
        IRefreshTokenRepo _refreshTokenRepo,
        ILogger<CleanupJobService> _logger) : ICleanupJobService
    {
        public async Task CleanupExpiredBookingsAsync(CancellationToken cancellationToken = default)
        {
            var expiredBookings = (await _unitOfWork.GetGenericRepo<Booking>()
                .GetAllAsync(new ExpiredPendingBookingsSpecification(DateTime.UtcNow), withTracking: true, cancellationToken))
                .ToList();

            if (expiredBookings.Count == 0)
            {
                _logger.LogInformation("BackgroundJob CleanupExpiredBookings | ExpiredBookings: 0 | At: {Timestamp}", DateTime.UtcNow);
                return;
            }

            var ticketRepo = _unitOfWork.GetGenericRepo<Ticket>();
            var cancelledPayments = 0;
            var deletedTickets = 0;

            foreach (var booking in expiredBookings)
            {
                booking.Status = BookingStatus.Expired;

                foreach (var payment in booking.Payments.Where(p => p.Status == PaymentStatus.Pending))
                {
                    payment.Status = PaymentStatus.Cancelled;
                    cancelledPayments++;
                }

                var tickets = booking.Tickets.ToList();
                deletedTickets += tickets.Count;
                foreach (var ticket in tickets)
                    ticketRepo.Delete(ticket);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "BackgroundJob CleanupExpiredBookings | ExpiredBookings: {BookingsCount} | CancelledPayments: {PaymentsCount} | DeletedTickets: {TicketsCount} | At: {Timestamp}",
                expiredBookings.Count, cancelledPayments, deletedTickets, DateTime.UtcNow);
        }

        public async Task CleanupExpiredRefreshTokensAsync(CancellationToken cancellationToken = default)
        {
            await _refreshTokenRepo.DeleteExpiredAsync(cancellationToken);
            _logger.LogInformation("BackgroundJob CleanupExpiredRefreshTokens | Completed | At: {Timestamp}", DateTime.UtcNow);
        }
    }
}