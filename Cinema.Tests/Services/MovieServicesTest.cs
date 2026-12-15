using Cinema.Core.Models;
using Cinema.Core.Repos;
using Cinema.Services.Implementation;
using Cinema.Services.Mappers;
using Cinema.ServicesAbstraction.Abstractions;
using Cinema.ServicesAbstraction.Exceptions;
using Cinema.Shared.Dtos.Movie;
using Cinema.Shared.Enums;
using Moq;

namespace Cinema.Tests.Services
{
    public class MovieServicesTest
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<IGenericRepo<Movie>> _movieRepo;
        private readonly Mock<IFileServices> _fileService;
        private readonly MovieMappers _movieMappers;
        private readonly MovieServices _services;
        private readonly Movie movie;

        public MovieServicesTest()
        {
            _unitOfWork = new();
            _fileService = new();
            _movieMappers = new();
            _movieRepo = new();

            _unitOfWork.Setup(e => e.GetGenericRepo<Movie>()).
                Returns(_movieRepo.Object);

            _services = new MovieServices(_unitOfWork.Object, _fileService.Object, _movieMappers);

            movie = new()
            {
                Id = Guid.NewGuid(),
                AvgRating = 0,
                DurationMinutes = 120,
                Genres = Genre.Action | Genre.Animation | Genre.Crime,
                IsActive = true,
                RatingsCount = 0,
                Title = "الفيل الازرق"
            };
        }

        #region GetMovie

        [Fact]
        public async Task GetMovie_WhenMovieExists_ReturnMovie()
        {
            _movieRepo.Setup(e => e.GetByIdAsync(movie.Id))
                 .ReturnsAsync(movie);

            var result = await _services.GetMovie(movie.Id);

            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(result.Data.Id, movie.Id);
            Assert.Equal(result.Data.Title, movie.Title);
            _movieRepo.Verify(e => e.GetByIdAsync(movie.Id), Times.Once);
        }

        [Fact]
        public async Task GetMovie_WhenNotFoundThisMove_ReturnNotFoundException()
        {
            Guid movieId = Guid.NewGuid();
            _movieRepo.Setup(e => e.GetByIdAsync(movieId))
                .ReturnsAsync((Movie?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _services.GetMovie(movieId));
        }

        #endregion GetMovie

        #region UpdateMovie

        [Fact]
        public async Task UpdateMovie_SuccesUpdated_NotFoundException()
        {
            var updateMovie = new UpdateMovieRequest
            {
                DurationMinutes = 130,
                Genres = Genre.Action,
                Title = "End Game"
            };
            Movie newMovie = new()
            {
                Genres = updateMovie.Genres,
                IsActive = movie.IsActive,
                DurationMinutes = updateMovie.DurationMinutes,
                AvgRating = movie.AvgRating,
                Id = movie.Id,
                RatingsCount = movie.RatingsCount,
                PosterUrl = movie.PosterUrl,
                PromoUrl = movie.PromoUrl,
                Title = updateMovie.Title
            };

            var result = await _services.UpdateMovie(movie.Id, updateMovie);

            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(result.Data.Title, newMovie.Title);
        }

        #endregion UpdateMovie
    }
}