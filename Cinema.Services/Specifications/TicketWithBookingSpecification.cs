using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class TicketWithBookingSpecification : BaseSpecification<Ticket>
    {
        public TicketWithBookingSpecification(Guid ticketId)
            : base(t => t.Id == ticketId)
        {
            AddIncluding(t => t.Booking);
            AddIncluding(t => t.Seat);
            AddIncluding(t => t.Showtime);
        }
    }
}