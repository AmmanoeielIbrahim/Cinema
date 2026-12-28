using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class TicketsByShowtimeAndSeatsSpecification : BaseSpecification<Ticket>
    {
        public TicketsByShowtimeAndSeatsSpecification(Guid showtimeId, IReadOnlyCollection<Guid> seatIds)
            : base(t => t.ShowtimeId == showtimeId && seatIds.Contains(t.SeatId))
        {
            AddIncluding(t => t.Booking);
        }
    }
}