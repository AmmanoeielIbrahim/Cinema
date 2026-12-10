using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class ShowtimeWithTicketsSpecification : BaseSpecification<Showtime>
    {
        public ShowtimeWithTicketsSpecification(Guid id)
            : base(e => e.Id == id)
        {
            AddIncluding(e => e.Tickets);
        }
    }
}