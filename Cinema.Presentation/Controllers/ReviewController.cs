using Cinema.Shared.Dtos.Review;

namespace Cinema.Presentation.Controllers
{
    [Authorize]
    public class ReviewController(IReviewServices _services,
        IValidator<CreateReviewRequest> _validatorCreate,
        IValidator<UpdateReviewRequest> _validatorUpdate) : ApiController
    {
        [HttpPost("AddReview")]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> CreateReview(CreateReviewRequest request)
        {
            CheckValidator(_validatorCreate, request);
            Guid userId = GetCurrentUserId();
            var result = await _services.AddReview(userId, request);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> UpdateReview(UpdateReviewRequest request)
        {
            CheckValidator(_validatorUpdate, request);
            Guid userId = GetCurrentUserId();
            var result = await _services.Update(userId, request);
            return Ok(result);
        }

        [HttpGet("{reviewId:guid}")]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> GetReview(Guid reviewId)
        {
            Guid userId = GetCurrentUserId();
            var result = await _services.GetReview(userId, reviewId);
            return Ok(result);
        }

        [HttpDelete("{reviewId:guid}")]
        public async Task<ActionResult<ApiResponse<ReviewResponse>>> DeleteReview(Guid reviewId)
        {
            Guid userId = GetCurrentUserId();
            var result = await _services.Delete(userId, reviewId);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ReviewResponse>>>> GetAll(int? pageIndex)
        {
            Guid userId = GetCurrentUserId();
            var result = await _services.GetAllReviews(userId, pageIndex);
            return Ok(result);
        }
    }
}