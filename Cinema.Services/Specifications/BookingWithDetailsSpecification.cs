using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class BookingWithDetailsSpecification : BaseSpecification<Booking>
    {
        public BookingWithDetailsSpecification(Guid bookingId)
            : base(b => b.Id == bookingId)
        {
            AddIncluding(b => b.Tickets);
            AddIncluding(b => b.Payments);
        }
    }
}