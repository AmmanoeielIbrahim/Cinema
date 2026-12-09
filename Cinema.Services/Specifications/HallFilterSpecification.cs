using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class HallFilterSpecification : BaseSpecification<Hall>
    {
        public HallFilterSpecification(int pageIndex) : base(e => e.isActive)
        {
            ApplyPagenation(pageIndex);
            AddOrder(e => e.Capacity);
        }

        public HallFilterSpecification() : base(e => e.isActive)
        {
        }
    }
}