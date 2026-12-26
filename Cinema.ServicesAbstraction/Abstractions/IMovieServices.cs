using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IMovieServices
    {
        Task<ApiResponse<MovieResponse>> CreateMovie(CreateMovieRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<MovieResponse>> GetMovie(Guid movieId, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagenatedResult<MovieResponse>>> GetAllMovies(MovieFiltersRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteMovie(Guid id, CancellationToken cancellationToken = default);

        Task<ApiResponse<MovieResponse>> UpdateMovie(Guid movieId, UpdateMovieRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UploadPoster(Guid movieId, IFormFile file, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UploadTrailer(Guid movieId, IFormFile file, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeletePoster(Guid movieId, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteTrailer(Guid movieId, CancellationToken cancellationToken = default);
    }
}