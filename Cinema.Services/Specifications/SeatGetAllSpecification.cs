using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class SeatGetAllSpecification : BaseSpecification<Seat>
    {
        public SeatGetAllSpecification(Guid hallId, int pageIndex) : this(hallId)
        {
            AddOrder(e => e.RowLabel);
            AddThenByAsc(e => e.SeatNumber);
            ApplyPagenation(pageIndex);
        }

        public SeatGetAllSpecification(Guid hallId) : base(e => e.HallId == hallId)
        {
        }
    }
}