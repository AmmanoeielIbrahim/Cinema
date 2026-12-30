using Cinema.Shared.Dtos.Movie;

namespace Cinema.Services.Implementation
{
    public class MovieServices(IUnitOfWork _unitOfWork, IFileServices _fileServices,
        MovieMappers _mappers, IDistributedCache _cache,
        ILogger<MovieServices> _logger, IHttpContextAccessor _httpContextAccessor) : IMovieServices
    {
        private const string MoviesCacheVersionKey = "movies:version";

        private static readonly DistributedCacheEntryOptions Options = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        };

        private async Task<string> GetMoviesCacheVersionAsync(CancellationToken cancellationToken)
        {
            var version = await _cache.GetStringAsync(MoviesCacheVersionKey, cancellationToken);
            if (!string.IsNullOrEmpty(version))
                return version;

            version = Guid.NewGuid().ToString("N");
            await _cache.SetStringAsync(MoviesCacheVersionKey, version, cancellationToken);
            return version;
        }

        private Task ChangeMoviesCacheVersionAsync(CancellationToken cancellationToken)
            => _cache.SetStringAsync(MoviesCacheVersionKey, Guid.NewGuid().ToString("N"), cancellationToken);

        private void LogMovieAction(string action, Guid movieId, string title)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var userEmail = principal?.FindFirstValue(ClaimTypes.Email)
                ?? "Unknown";

            _logger.LogInformation(
                "Movie {Action} | MovieId: {MovieId} | Title: {Title} | ByUserId: {UserId} | ByUserEmail: {UserEmail} | At: {Timestamp}",
                action, movieId, title, userId, userEmail, DateTime.UtcNow);
        }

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

            LogMovieAction("Create", model.Id, model.Title);
            await ChangeMoviesCacheVersionAsync(cancellationToken);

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
            LogMovieAction("Delete", movie.Id, movie.Title);
            await ChangeMoviesCacheVersionAsync(cancellationToken);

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
            LogMovieAction("Delete Poster", movie.Id, movie.Title);
            await ChangeMoviesCacheVersionAsync(cancellationToken);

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
            LogMovieAction("Update", movie.Id, movie.Title);
            await ChangeMoviesCacheVersionAsync(cancellationToken);

            var response = _mappers.ToDto(movie);
            return ApiResponse<MovieResponse>.Success(response);
        }

        public async Task<ApiResponse<string>> UploadPoster(Guid movieId, IFormFile file, CancellationToken cancellationToken = default)
        {
            var movie = await FindMovie(movieId, cancellationToken);
            var relativePath = await _fileServices.UploadImageAsync(file, "posters", cancellationToken: cancellationToken);

            var oldPosterUrl = movie.PosterUrl;
            movie.PosterUrl = relativePath;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogMovieAction("Upload Poster", movie.Id, movie.Title);
            await ChangeMoviesCacheVersionAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldPosterUrl))
                _fileServices.DeleteFile(oldPosterUrl);

            return ApiResponse<string>.Success(relativePath);
        }

        public async Task<ApiResponse<PagenatedResult<MovieResponse>>> GetAllMovies(MovieFiltersRequest request, CancellationToken cancellationToken = default)
        {
            if (request.PageIndex < 1) request.PageIndex = 1;

            var version = await GetMoviesCacheVersionAsync(cancellationToken);
            var cacheKey = $"movies:all::{version}::{request.Name?.Trim().ToLowerInvariant()}::{request.Min}::{request.Max}::{(int)request.Genres}::{request.AvgRating}::{request.PageIndex}";

            var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);
            if (!string.IsNullOrEmpty(cached))
            {
                var cachedResult = JsonSerializer.Deserialize<ApiResponse<PagenatedResult<MovieResponse>>>(cached);
                if (cachedResult is not null)
                    return cachedResult;
            }

            var specification = new MovieFiltersSpecification(request, request.PageIndex);
            var movies = await _unitOfWork.GetGenericRepo<Movie>().GetAllAsync(specification, cancellationToken: cancellationToken);
            var dtos = _mappers.ToDtos(movies);

            var specificationCount = new MovieFiltersSpecification(request);
            var moviesCount = await _unitOfWork.GetGenericRepo<Movie>().GetCountAsync(specificationCount, cancellationToken);
            var result = PagenatedResult<MovieResponse>.Success(request.PageIndex, specification.Take, moviesCount, dtos);

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result), Options, cancellationToken);
            return result;
        }
    }
}
