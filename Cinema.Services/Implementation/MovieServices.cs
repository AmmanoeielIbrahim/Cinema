using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Services.Implementation
{
    public class MovieServices(IUnitOfWork _unitOfWork, IFileServices _fileServices,
        MovieMappers _mappers) : IMovieServices
    {
        private async Task<Movie> FindMovie(Guid movieId, CancellationToken cancellationToken)
        {
            Movie? movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(movieId, cancellationToken);
            if (movie is null || !movie.IsActive)
                throw new NotFoundException("Not Found movie with this id");
            return movie;
        }

        public async Task<ApiResponse<MovieResponse>> CreateMovie(CreateMovieRequest request, CancellationToken cancellationToken = default)
        {
            var normalizedTitle = request.Title.Trim();
            var specification = new MovieByTitleSpecification(normalizedTitle);
            var exists = await _unitOfWork.GetGenericRepo<Movie>().GetCountAsync(specification, cancellationToken) > 0;
            if (exists)
                throw new ConflictException($"A movie with the title '{normalizedTitle}' already exists.");

            Movie model = _mappers.ToEntity(request);
            model.Title = normalizedTitle;
            await _unitOfWork.GetGenericRepo<Movie>().AddAsync(model, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new ConflictException($"A movie with the title '{normalizedTitle}' already exists.");
            }

            MovieResponse response = _mappers.ToDto(model);
            return ApiResponse<MovieResponse>.Success(response);
        }

        public async Task<ApiResponse<bool>> DeleteMovie(Guid movieId, CancellationToken cancellationToken = default)
        {
            var movie = await FindMovie(movieId, cancellationToken);

            var hasUpcomingShowtimes = await _unitOfWork.GetGenericRepo<Showtime>()
                .GetCountAsync(new UpcomingShowtimesByMovieSpecification(movieId, DateTime.UtcNow), cancellationToken) > 0;
            if (hasUpcomingShowtimes)
                throw new ConflictException("Cannot delete movie with upcoming showtimes");

            movie.IsActive = false;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeletePoster(Guid movieId, CancellationToken cancellationToken = default)
        {
            var movie = await FindMovie(movieId, cancellationToken);
            if (string.IsNullOrEmpty(movie.PosterUrl))
                throw new BadRequestException("Dont have Poster.");

            var oldPosterUrl = movie.PosterUrl;
            movie.PosterUrl = null;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _fileServices.DeleteFile(oldPosterUrl);
            return ApiResponse<bool>.Success(true, "Poster removed successfully.");
        }

        public async Task<ApiResponse<MovieResponse>> GetMovie(Guid id, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.GetGenericRepo<Movie>()
                .GetByIdAsync(new MovieFiltersSpecification(id), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Not Found movie with this id");

            var dto = _mappers.ToDto(movie);
            return ApiResponse<MovieResponse>.Success(dto);
        }

        public async Task<ApiResponse<MovieResponse>> UpdateMovie(Guid movieId, UpdateMovieRequest request, CancellationToken cancellationToken = default)
        {
            var movie = await FindMovie(movieId, cancellationToken);

            movie.DurationMinutes = request.DurationMinutes;
            movie.Genres = request.Genres;
            movie.Title = request.Title;
            movie.PromoUrl = string.IsNullOrWhiteSpace(request.PromoUrl) ? null : request.PromoUrl;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = _mappers.ToDto(movie);
            return ApiResponse<MovieResponse>.Success(response);
        }

        public async Task<ApiResponse<string>> UploadPoster(Guid movieId, IFormFile file, CancellationToken cancellationToken = default)
        {
            var movie = await FindMovie(movieId, cancellationToken);
            var relativePath = await _fileServices.UploadImageAsync(file, "posters");

            var oldPosterUrl = movie.PosterUrl;
            movie.PosterUrl = relativePath;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldPosterUrl))
                _fileServices.DeleteFile(oldPosterUrl);

            return ApiResponse<string>.Success(relativePath);
        }

        public async Task<ApiResponse<PagenatedResult<MovieResponse>>> GetAllMovies(MovieFiltersRequest request, CancellationToken cancellationToken = default)
        {
            if (request.PageIndex == 0) request.PageIndex = 1;

            var specification = new MovieFiltersSpecification(request, request.PageIndex);
            var movies = await _unitOfWork.GetGenericRepo<Movie>().GetAllAsync(specification, cancellationToken: cancellationToken);
            var dtos = _mappers.ToDtos(movies);

            var specificationCount = new MovieFiltersSpecification(request);
            var moviesCount = await _unitOfWork.GetGenericRepo<Movie>().GetCountAsync(specificationCount, cancellationToken);
            return PagenatedResult<MovieResponse>.Success(request.PageIndex, specification.Take, moviesCount, dtos);
        }
    }
}