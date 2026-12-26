using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class UpcomingShowtimesByHallSpecification : BaseSpecification<Showtime>
    {
        public UpcomingShowtimesByHallSpecification(Guid hallId, DateTime now)
            : base(e => e.HallId == hallId && e.StartTime >= now)
        {
        }
    }
}