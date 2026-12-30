using Cinema.Shared.Dtos.Review;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class ReviewMappers
    {
        public partial Review ToEntity(CreateReviewRequest request);

        public partial ReviewResponse ToDto(Review model);
    }
}
