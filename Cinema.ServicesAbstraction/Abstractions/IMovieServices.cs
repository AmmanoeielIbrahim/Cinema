using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IMovieServices
    {
        Task<ApiResponse<MovieResponse>> CreateMovie(CreateMovieRequest request);

        Task<ApiResponse<MovieResponse>> GetMovie(Guid movieId);

        Task<ApiResponse<PagenatedResult<MovieResponse>>> GetAllMovies(MovieFiltersRequest request);

        Task<ApiResponse<bool>> DeleteMovie(Guid id);

        Task<ApiResponse<MovieResponse>> UpdateMovie(Guid movieId, UpdateMovieRequest request);

        Task<ApiResponse<string>> UploadPoster(Guid movieId, IFormFile file);

        Task<ApiResponse<string>> UploadTrailer(Guid movieId, IFormFile file);

        Task<ApiResponse<bool>> DeletePoster(Guid movieId);

        Task<ApiResponse<bool>> DeleteTrailer(Guid movieId);
    }
}