using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class SeatsByHallAndRowSpecification : BaseSpecification<Seat>
    {
        public SeatsByHallAndRowSpecification(Guid hallId, string rowLabel)
            : base(e => e.HallId == hallId && e.RowLabel == rowLabel)
        {
        }
    }
}
