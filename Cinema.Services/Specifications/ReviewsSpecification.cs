using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class ReviewsSpecification : BaseSpecification<Review>
    {
        public ReviewsSpecification(Guid movieID) : base(e => e.MovieId == movieID)
        {
        }

        public ReviewsSpecification(Guid movieID, int pageIndex) : this(movieID)
        {
            AddOrderDesc(e => e.Rating);
            AddOrder(e => e.CreatedAt);
            ApplyPagenation(pageIndex);
        }
    }
}