using Cinema.Shared.Dtos.Review;

namespace Cinema.Presentation.Controllers
{
    [Authorize]
    public class ReviewController(IReviewServices _services,
        IValidator<CreateReviewRequest> _validatorCreate,
        IValidator<UpdateReviewRequest> _validatorUpdate) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> CreateReview(CreateReviewRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorCreate, request);
            Guid userId = GetCurrentUserId();
            var result = await _services.AddReview(userId, request, cancellationToken);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> UpdateReview(UpdateReviewRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorUpdate, request);
            Guid userId = GetCurrentUserId();
            var result = await _services.Update(userId, request, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{reviewId:guid}")]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> GetReview(Guid reviewId, CancellationToken cancellationToken)
        {
            Guid userId = GetCurrentUserId();
            var result = await _services.GetReview(userId, reviewId, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{reviewId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteReview(Guid reviewId, CancellationToken cancellationToken)
        {
            Guid userId = GetCurrentUserId();
            var result = await _services.Delete(userId, reviewId, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("movie/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ReviewResponse>>>> GetAll(Guid movieId, int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _services.GetAllReviews(movieId, pageIndex, cancellationToken);
            return Ok(result);
        }
    }
}