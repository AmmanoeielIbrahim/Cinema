using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class BookingsByUserSpecification : BaseSpecification<Booking>
    {
        public BookingsByUserSpecification(Guid userId)
            : base(b => b.UserId == userId)
        {
            AddIncluding(b => b.Tickets);
            AddOrderDesc(b => b.CreatedAt);
        }
    }
}
