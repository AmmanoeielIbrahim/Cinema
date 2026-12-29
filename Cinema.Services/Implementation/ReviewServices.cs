using Cinema.Shared.Dtos.Review;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Cinema.Services.Implementation
{
    public class ReviewServices(IReviewRepo _reviewRepo, IUnitOfWork _unitOfWork,
        ReviewMappers _mappers, IDistributedCache _cache) : IReviewServices
    {
        private const string ReviewsCacheVersionKey = "review:version";

        private static readonly DistributedCacheEntryOptions Options = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7)
        };

        private async Task<string> GetReviewsCacheVersionAsync(CancellationToken cancellationToken)
        {
            var version = await _cache.GetStringAsync(ReviewsCacheVersionKey, cancellationToken);
            if (!string.IsNullOrEmpty(version))
                return version;

            version = Guid.NewGuid().ToString("N");
            await _cache.SetStringAsync(ReviewsCacheVersionKey, version, cancellationToken);
            return version;
        }

        private Task ChangeReviewCacheVersionAsync(CancellationToken cancellationToken)
            => _cache.SetStringAsync(ReviewsCacheVersionKey, Guid.NewGuid().ToString("N"), cancellationToken);

        private async Task<Review> FindReview(Guid reviewId, Guid userId, CancellationToken cancellationToken = default)
        {
            var review = await _unitOfWork.GetGenericRepo<Review>().GetByIdAsync(reviewId, cancellationToken) ??
                throw new NotFoundException("Not Found review with this Id");
            if (review.UserId != userId)
                throw new ForbiddenException("Your not allowed to access this review");
            return review;
        }

        private async Task<Movie> FindMovie(Guid movieId, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(movieId, cancellationToken);
            if (movie is null || !movie.IsActive)
                throw new NotFoundException("Not Found movie with this id");
            return movie;
        }

        public async Task<ApiResponse<ReviewResponse>> AddReview(Guid userId, CreateReviewRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _reviewRepo.HaveAtLeastBooking(userId, request.MovieId, cancellationToken))
                throw new BadRequestException("At least one Booking Succes because you can Share your Review.");

            var movie = await FindMovie(request.MovieId, cancellationToken);

            var alreadyReviewed = await _unitOfWork.GetGenericRepo<Review>()
                .GetCountAsync(new ReviewsSpecification(request.MovieId, userId), cancellationToken) > 0;
            if (alreadyReviewed)
                throw new ConflictException("You have already reviewed this movie");

            Review review = _mappers.ToEntity(request);
            review.UserId = userId;
            review.CreatedAt = DateTime.UtcNow;
            double totalrating = (movie.AvgRating * movie.RatingsCount) + request.Rating;
            movie.RatingsCount++;
            movie.AvgRating = totalrating / movie.RatingsCount;

            await _unitOfWork.GetGenericRepo<Review>().AddAsync(review, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ChangeReviewCacheVersionAsync(cancellationToken);

            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> Delete(Guid userId, Guid reviewId, CancellationToken cancellationToken = default)
        {
            var review = await FindReview(reviewId, userId, cancellationToken);
            var movie = await FindMovie(review.MovieId, cancellationToken);

            double totalrating = (movie.AvgRating * movie.RatingsCount) - review.Rating;
            movie.RatingsCount--;
            movie.AvgRating = movie.RatingsCount <= 0 ? 0 : totalrating / movie.RatingsCount;

            _unitOfWork.GetGenericRepo<Review>().Delete(review);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ChangeReviewCacheVersionAsync(cancellationToken);

            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<ReviewResponse>>> GetAllReviews(Guid movieId, int? pageIndex, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.GetGenericRepo<Movie>()
                .GetByIdAsync(new MovieFiltersSpecification(movieId), withTracking: false, cancellationToken);
            if (movie is null)
                throw new NotFoundException("Not Found movie with this id");

            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;

            var version = await GetReviewsCacheVersionAsync(cancellationToken);
            var cacheKey = $"reviews:all::{version}::{movieId:N}::{pageIndex}";

            var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);
            if (!string.IsNullOrEmpty(cached))
            {
                var cachedResult = JsonSerializer.Deserialize<ApiResponse<PagenatedResult<ReviewResponse>>>(cached);
                if (cachedResult is not null)
                    return cachedResult;
            }

            var specification = new ReviewsSpecification(movieId, pageIndex.Value);
            var reviews = await _unitOfWork.GetGenericRepo<Review>().GetAllAsync(specification, cancellationToken: cancellationToken);
            var dtos = reviews.Select(_mappers.ToDto);

            var specificationCount = new ReviewsSpecification(movieId);
            var reviewsCount = await _unitOfWork.GetGenericRepo<Review>().GetCountAsync(specificationCount, cancellationToken);

            var result = PagenatedResult<ReviewResponse>.Success(pageIndex.Value, specification.Take, reviewsCount, dtos);
            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result), Options, cancellationToken);

            return result;
        }

        public async Task<ApiResponse<ReviewResponse>> GetReview(Guid userId, Guid reviewId, CancellationToken cancellationToken = default)
        {
            var review = await FindReview(reviewId, userId, cancellationToken);
            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }

        public async Task<ApiResponse<ReviewResponse>> Update(Guid userId, UpdateReviewRequest request, CancellationToken cancellationToken = default)
        {
            var review = await FindReview(request.reviewId, userId, cancellationToken);
            var movie = await FindMovie(review.MovieId, cancellationToken);

            double totalrating = (movie.AvgRating * movie.RatingsCount) - review.Rating + request.Rating;
            movie.AvgRating = totalrating / movie.RatingsCount;

            review.CreatedAt = DateTime.UtcNow;
            review.Comment = request.Comment;
            review.Rating = request.Rating;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ChangeReviewCacheVersionAsync(cancellationToken);

            var dto = _mappers.ToDto(review);
            return ApiResponse<ReviewResponse>.Success(dto);
        }
    }
}