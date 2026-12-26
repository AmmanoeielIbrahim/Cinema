using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class HallFilterSpecification : BaseSpecification<Hall>
    {
        public HallFilterSpecification(int pageIndex) : base(e => e.IsActive)
        {
            ApplyPagenation(pageIndex);
            AddOrder(e => e.Capacity);
            AddThenByAsc(e => e.Id);
        }

        public HallFilterSpecification() : base(e => e.IsActive)
        {
        }

        public HallFilterSpecification(Guid hallId) : base(e => e.Id == hallId && e.IsActive)
        {
        }
    }
}