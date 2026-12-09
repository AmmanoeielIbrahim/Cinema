using Cinema.Core.Repos;
using Cinema.Services.Specifications;
using Cinema.Shared.Dtos.Movie;
using Microsoft.AspNetCore.Http;

namespace Cinema.Services.Implementation
{
    public class MovieServices(IUnitOfWork _unitOfWork, IFileServices _fileServices,
        MovieMappers _mappers) : IMovieServices
    {
        private async Task<Movie> FindMovie(Guid movieId)
        {
            Movie? movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(movieId);
            if (movie is null || !movie.IsActive)
                throw new NotFoundException("Not Found movie with this id");
            return movie;
        }

        public async Task<ApiResponse<MovieResponse>> CreateMovie(CreateMovieRequest request)
        {
            Movie model = _mappers.ToEntity(request);
            await _unitOfWork.GetGenericRepo<Movie>().AddAsync(model);
            await _unitOfWork.SaveChanagesAsync();
            MovieResponse response = _mappers.ToDto(model);
            return ApiResponse<MovieResponse>.Success(response);
        }

        public async Task<ApiResponse<bool>> DeleteMovie(Guid movieId)
        {
            var movie = await FindMovie(movieId);

            movie.IsActive = false;
            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeletePoster(Guid movieId)
        {
            var movie = await FindMovie(movieId);
            if (string.IsNullOrEmpty(movie.PosterUrl))
                throw new BadRequestException("Dont have Poster.");

            _fileServices.DeleteFile(movie.PosterUrl);
            movie.PosterUrl = null;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<bool>.Success(true, "Poster removed successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteTrailer(Guid movieId)
        {
            var movie = await FindMovie(movieId);
            if (string.IsNullOrEmpty(movie.PromoUrl))
                throw new BadRequestException("Dont have Poster.");

            _fileServices.DeleteFile(movie.PromoUrl);
            movie.PromoUrl = null;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<bool>.Success(true, "Promo removed successfully.");
        }

        public async Task<ApiResponse<MovieResponse>> GetMovie(Guid id)
        {
            var movie = await FindMovie(id);
            var dto = _mappers.ToDto(movie);
            return ApiResponse<MovieResponse>.Success(dto);
        }

        public async Task<ApiResponse<MovieResponse>> UpdateMovie(Guid movieId, UpdateMovieRequest request)
        {
            var movie = await FindMovie(movieId);

            movie.DurationMinutes = request.DurationMinutes;
            movie.Genres = request.Genres;
            movie.Title = request.Title;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();

            var response = _mappers.ToDto(movie);

            return ApiResponse<MovieResponse>.Success(response);
        }

        public async Task<ApiResponse<string>> UploadPoster(Guid movieId, IFormFile file)
        {
            var movie = await FindMovie(movieId);
            var relativePath = await _fileServices.UploadImageAsync(file, "posters");

            if (!string.IsNullOrWhiteSpace(movie.PosterUrl))
                _fileServices.DeleteFile(relativePath);
            movie.PosterUrl = relativePath;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<string>.Success(relativePath);
        }

        public async Task<ApiResponse<string>> UploadTrailer(Guid movieId, IFormFile file)
        {
            var movie = await FindMovie(movieId);
            var relativePath = await _fileServices.UploadVideoAsync(file, "trailers");

            if (!string.IsNullOrWhiteSpace(movie.PromoUrl))
                _fileServices.DeleteFile(relativePath);
            movie.PromoUrl = relativePath;

            _unitOfWork.GetGenericRepo<Movie>().Update(movie);
            await _unitOfWork.SaveChanagesAsync();

            return ApiResponse<string>.Success(relativePath);
        }

        public async Task<ApiResponse<PagenatedResult<MovieResponse>>> GetAllMovies(MovieFiltersRequest request)
        {
            if (request.PageIndex == 0) request.PageIndex = 1;

            var specification = new MovieFiltersSpecification(request, request.PageIndex);
            var movies = await _unitOfWork.GetGenericRepo<Movie>().GetAllAsync(specification);
            var dtos = _mappers.ToDtos(movies);

            var specificationCount = new MovieFiltersSpecification(request);
            var moviesCount = await _unitOfWork.GetGenericRepo<Movie>().GetCountAsync(specificationCount);
            return PagenatedResult<MovieResponse>.Success(request.PageIndex, dtos.Count(), moviesCount, dtos);
        }
    }
}