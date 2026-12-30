namespace Cinema.Services.Specifications
{
    internal class ExpiredPendingBookingsSpecification : BaseSpecification<Booking>
    {
        public ExpiredPendingBookingsSpecification(DateTime now)
            : base(b => b.Status == BookingStatus.Pending && b.ExpiresAt <= now)
        {
            AddIncluding(b => b.Tickets);
            AddIncluding(b => b.Payments);
        }
    }
}
