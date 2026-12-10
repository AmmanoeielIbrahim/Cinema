using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class SeatCheckFullDataSpecification : BaseSpecification<Seat>
    {
        public SeatCheckFullDataSpecification(Guid hallId, string rowLabel, int seatNumber)
            : base(e => e.HallId == hallId && e.RowLabel == rowLabel && e.SeatNumber == seatNumber)
        {
        }
    }
}