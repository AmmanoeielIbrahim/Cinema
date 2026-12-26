using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.Services.Implementation
{
    public class ShowtimeServices(IUnitOfWork _unitOfWork, ShowtimeMappers _showtimeMappers,
        IShowtimeRepo _showtimeRepo) : IShowtimeServices
    {
        public async Task<ApiResponse<ShowtimeResponse>> CreateShowtimesAsync(CreateShowtimeRequest request, CancellationToken cancellationToken = default)
        {
            var hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(request.HallId, cancellationToken);
            if (hall is null || !hall.IsActive)
                throw new NotFoundException($"Not Found Hall with this ID");
            var movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(request.MovieId, cancellationToken);
            if (movie is null || !movie.IsActive)
                throw new NotFoundException($"Not Found Movie with this ID");

            var endtime = request.StartTime.AddMinutes(movie.DurationMinutes);
            if (!await _showtimeRepo.ValidShowTime(null, request.HallId, request.StartTime, endtime, cancellationToken))
                throw new BadRequestException($"This showtime overlaps with another showtime in the same hall");

            Showtime showtime = _showtimeMappers.ToEntity(request);
            await _unitOfWork.GetGenericRepo<Showtime>().AddAsync(showtime, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            showtime.Movie = movie;
            showtime.Hall = hall;

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }

        public async Task<ApiResponse<bool>> DeleteShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken = default)
        {
            var specification = new ShowtimeWithTicketsSpecification(showtimeId);
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification, cancellationToken: cancellationToken) ??
                throw new NotFoundException($"Not Found Showtime with this ID");
            if (showtime.Tickets.Any())
                throw new BadRequestException($"Cannot delete showtime with tickets sold");

            _unitOfWork.GetGenericRepo<Showtime>().Delete(showtime);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<ICollection<MapSeatsResponse>>> GetMapSeatAsync(Guid showtimeId, CancellationToken cancellationToken = default)
        {
            var result = await _showtimeRepo.GetSeatMap(showtimeId, cancellationToken) ??
                throw new NotFoundException($"Not Found Showtime with this ID");
            return ApiResponse<ICollection<MapSeatsResponse>>.Success(result);
        }

        public async Task<ApiResponse<ShowtimeResponse>> GetShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken = default)
        {
            var specification = new ShowtimeWithHallAndMovieSpecification(showtimeId);
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification, withTracking: false, cancellationToken) ??
                throw new NotFoundException($"Not Found Showtime with this ID");

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }

        public async Task<ApiResponse<PagenatedResult<ShowtimeResponse>>> GetShowtimesAsync(ShowtimeFilter filter, CancellationToken cancellationToken = default)
        {
            if (filter.PageIndex == null || filter.PageIndex <= 0) filter.PageIndex = 1;

            var specification = new ShowtimeFiltersSpecification(filter, filter.PageIndex.Value);
            var showtimes = await _unitOfWork.GetGenericRepo<Showtime>().GetAllAsync(specification, cancellationToken: cancellationToken);
            var dtos = _showtimeMappers.ToDtos(showtimes);

            var specificationForCount = new ShowtimeFiltersSpecification(filter);
            var totalCount = await _unitOfWork.GetGenericRepo<Showtime>().GetCountAsync(specificationForCount, cancellationToken);

            return PagenatedResult<ShowtimeResponse>.Success(filter.PageIndex.Value, specification.Take, totalCount, dtos);
        }

        public async Task<ApiResponse<ShowtimeResponse>> UpdateShowtimeAsync(Guid showtimeId, UpdateShowtimeRequest request, CancellationToken cancellationToken = default)
        {
            var specification = new ShowtimeWithTicketsSpecification(showtimeId);
            Showtime showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification, cancellationToken: cancellationToken) ??
                  throw new NotFoundException($"Not Found Showtime with this ID");

            if (showtime.Tickets.Any())
                throw new BadRequestException($"Cannot update showtime with tickets sold");

            Hall? hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(request.HallId, cancellationToken);
            if (hall is null || !hall.IsActive)
                throw new NotFoundException($"Not Found Hall with this ID");

            showtime.Movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(showtime.MovieId, cancellationToken) ?? default!;

            var endtime = request.StartTime.AddMinutes(showtime.Movie.DurationMinutes);
            if (!await _showtimeRepo.ValidShowTime(showtimeId, request.HallId, request.StartTime, endtime, cancellationToken))
                throw new BadRequestException($"This showtime overlaps with another showtime in the same hall");

            showtime.HallId = request.HallId;
            showtime.Price = request.Price;
            showtime.StartTime = request.StartTime;
            showtime.Hall = hall;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }
    }
}