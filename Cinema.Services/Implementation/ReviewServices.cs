using Cinema.Shared.Dtos.Review;

namespace Cinema.Services.Implementation
{
    public class ReviewServices(IReviewRepo _reviewRepo, IUnitOfWork _unitOfWork,
        ReviewMappers _mappers) : IReviewServices
    {
        private async Task<Review> FindReview(Guid reviewId, Guid userId)
        {
            var review = await _unitOfWork.GetGenericRepo<Review>().GetByIdAsync(reviewId) ??
                throw new NotFoundException("Not Found review with this Id");
            if (review.UserId != userId)
                throw new ForbiddenException("Your not allowed to access this review");
            return review;
        }

        private async Task<Movie> FindMovie(Guid movieId)
            => await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(movieId) ??
                throw new NotFoundException("Not Found movie with this id");

        public async Task<ApiResponse<ReviewResponse>> AddReview(Guid userId, CreateReviewRequest request)
        {
            if (!await _reviewRepo.HaveAtLeastBooking(userId))
                throw new BadRequestException("At least one Booking Succes because you can Share your Review.");

            var movie = await FindMovie(request.MovieId);
            Review review = _mappers.ToEntity(request);

            review.CreatedAt = DateTime.UtcNow;
            double totalrating = (movie.AvgRating * movie.RatingsCount) + request.Rating;
            movie.RatingsCount++;
            movie.AvgRating = totalrating / movie.RatingsCount;

            await _unitOfWork.GetGenericRepo<Review>().AddAsync(review);
            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> Delete(Guid userId, Guid reviewId)
        {
            var review = await FindReview(reviewId, userId);
            var movie = await FindMovie(review.MovieId);

            double totalrating = (movie.AvgRating * movie.RatingsCount) - review.Rating;
            movie.RatingsCount--;
            movie.AvgRating = totalrating / movie.RatingsCount;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            _unitOfWork.GetGenericRepo<Review>().Delete(review);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<ReviewResponse>>> GetAllReviews(Guid movieId, int? pageIndex)
        {
            await FindMovie(movieId);
            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;

            var specification = new ReviewsSpecification(movieId, pageIndex.Value);
            var reviews = await _unitOfWork.GetGenericRepo<Review>().GetAllAsync(specification);
            var dtos = reviews.Select(_mappers.ToDto);

            var specificationCount = new ReviewsSpecification(movieId);
            var reviewsCount = await _unitOfWork.GetGenericRepo<Review>().GetCountAsync(specificationCount);

            return PagenatedResult<ReviewResponse>.Success(pageIndex.Value, reviews.Count(), reviewsCount, dtos);
        }

        public async Task<ApiResponse<ReviewResponse>> GetReview(Guid userId, Guid reviewId)
        {
            var review = await FindReview(reviewId, userId);
            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }

        public async Task<ApiResponse<ReviewResponse>> Update(Guid userId, UpdateReviewRequest request)
        {
            var review = await FindReview(request.reviewId, userId);
            var movie = await FindMovie(review.MovieId);

            double totalrating = (movie.AvgRating * movie.RatingsCount) - review.Rating + request.Rating;
            movie.AvgRating = totalrating / movie.RatingsCount;

            review.CreatedAt = DateTime.UtcNow;
            review.Comment = request.Comment;
            review.Rating = request.Rating;

            _unitOfWork.GetGenericRepo<Review>().Update(review);
            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }
    }
}