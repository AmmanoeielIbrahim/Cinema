using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class SeatByIdSpecification : BaseSpecification<Seat>
    {
        public SeatByIdSpecification(Guid seatId)
            : base(e => e.Id == seatId)
        {
        }
    }
}
