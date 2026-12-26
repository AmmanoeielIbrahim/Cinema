using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class TicketsBySeatSpecification : BaseSpecification<Ticket>
    {
        public TicketsBySeatSpecification(Guid seatId)
            : base(e => e.SeatId == seatId)
        {
        }
    }
}
