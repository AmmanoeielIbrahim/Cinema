using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class SeatsByIdsAndHallSpecification : BaseSpecification<Seat>
    {
        public SeatsByIdsAndHallSpecification(Guid hallId, IReadOnlyCollection<Guid> seatIds)
            : base(s => s.HallId == hallId && seatIds.Contains(s.Id))
        {
        }
    }
}