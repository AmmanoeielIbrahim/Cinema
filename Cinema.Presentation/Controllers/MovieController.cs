using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;

namespace Cinema.Presentation.Controllers
{
    public class MovieController(IMovieServices _movieServices,
        IValidator<CreateMovieRequest> _validatorCreate, IValidator<UpdateMovieRequest> _validatorUpdate,
        IValidator<MovieFiltersRequest> _validatorFilter) : ApiController
    {
        [HttpGet("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> GetMovie(Guid movieId, CancellationToken cancellationToken)
        {
            var result = await _movieServices.GetMovie(movieId, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteMovie(Guid movieId, CancellationToken cancellationToken)
        {
            var result = await _movieServices.DeleteMovie(movieId, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Poster/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePoster(Guid movieId, CancellationToken cancellationToken)
        {
            var result = await _movieServices.DeletePoster(movieId, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Trailer/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteTrailer(Guid movieId, CancellationToken cancellationToken)
        {
            var result = await _movieServices.DeleteTrailer(movieId, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> CreateMovie(CreateMovieRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorCreate, request);
            var result = await _movieServices.CreateMovie(request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> UpdateMovie(UpdateMovieRequest request, Guid movieId, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorUpdate, request);
            var result = await _movieServices.UpdateMovie(movieId, request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Poster/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<string>>> UploadPoster(Guid movieId, IFormFile file, CancellationToken cancellationToken)
        {
            var result = await _movieServices.UploadPoster(movieId, file, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Trailer/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<string>>> UploadTrailer(Guid movieId, IFormFile file, CancellationToken cancellationToken)
        {
            var result = await _movieServices.UploadTrailer(movieId, file, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<MovieResponse>>>> GetMovies
            ([FromQuery] MovieFiltersRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorFilter, request);
            var result = await _movieServices.GetAllMovies(request, cancellationToken);
            return Ok(result);
        }
    }
}