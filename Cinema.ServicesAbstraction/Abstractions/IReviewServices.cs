using Cinema.Shared.Dtos.Review;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IReviewServices
    {
        Task<ApiResponse<ReviewResponse>> AddReview(Guid userId, CreateReviewRequest request);

        Task<ApiResponse<ReviewResponse>> Update(Guid userId, UpdateReviewRequest request);

        Task<ApiResponse<bool>> Delete(Guid userId, Guid reviewId);

        Task<ApiResponse<PagenatedResult<ReviewResponse>>> GetAllReviews(Guid movieId, int? pageIndex);

        Task<ApiResponse<ReviewResponse>> GetReview(Guid userId, Guid reviewId);
    }
}