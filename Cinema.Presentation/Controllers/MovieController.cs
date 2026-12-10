using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;

namespace Cinema.Presentation.Controllers
{
    public class MovieController(IMovieServices _movieServices,
        IValidator<CreateMovieRequest> _validatorCreate, IValidator<UpdateMovieRequest> _validatorUpdate,
        IValidator<MovieFiltersRequest> _validatorFilter) : ApiController
    {
        [HttpGet("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> GetMovie(Guid movieId)
        {
            var result = await _movieServices.GetMovie(movieId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteMovie(Guid movieId)
        {
            var result = await _movieServices.DeleteMovie(movieId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Poster/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePoster(Guid movieId)
        {
            var result = await _movieServices.DeletePoster(movieId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Trailer/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteTrailer(Guid movieId)
        {
            var result = await _movieServices.DeleteTrailer(movieId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> CreateMovie(CreateMovieRequest request)
        {
            CheckValidator(_validatorCreate, request);
            var result = await _movieServices.CreateMovie(request);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<MovieResponse>>> UpdateMovie(UpdateMovieRequest request, Guid movieId)
        {
            CheckValidator(_validatorUpdate, request);
            var result = await _movieServices.UpdateMovie(movieId, request);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Poster/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<string>>> UploadPoster(Guid movieId, IFormFile file)
        {
            var result = await _movieServices.UploadPoster(movieId, file);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Trailer/{movieId:guid}")]
        public async Task<ActionResult<ApiResponse<string>>> UploadTrailer(Guid movieId, IFormFile file)
        {
            var result = await _movieServices.UploadTrailer(movieId, file);
            return Ok(result);
        }

        [HttpGet("Movies")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<MovieResponse>>>> GetMovies
            ([FromQuery] MovieFiltersRequest request)
        {
            CheckValidator(_validatorFilter, request);
            var result = await _movieServices.GetAllMovies(request);
            return Ok(result);
        }
    }
}