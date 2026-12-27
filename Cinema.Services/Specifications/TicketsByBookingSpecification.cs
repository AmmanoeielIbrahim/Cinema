using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class TicketsByBookingSpecification : BaseSpecification<Ticket>
    {
        public TicketsByBookingSpecification(Guid bookingId)
            : base(t => t.BookingId == bookingId)
        {
            AddIncluding(t => t.Seat);
        }
    }
}
