using Cinema.Shared.Dtos.Review;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IReviewServices
    {
        Task<ApiResponse<ReviewResponse>> AddReview(Guid userId, CreateReviewRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<ReviewResponse>> Update(Guid userId, UpdateReviewRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> Delete(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagenatedResult<ReviewResponse>>> GetAllReviews(Guid movieId, int? pageIndex, CancellationToken cancellationToken = default);

        Task<ApiResponse<ReviewResponse>> GetReview(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);
    }
}