using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.Services.Implementation
{
    public class ShowtimeServices(IUnitOfWork _unitOfWork, ShowtimeMappers _showtimeMappers,
        IShowtimeRepo _showtimeRepo) : IShowtimeServices
    {
        public async Task<ApiResponse<ShowtimeResponse>> CreateShowtimesAsync(CreateShowtimeRequest request)
        {
            var hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(request.HallId) ??
                throw new NotFoundException($"Not Found Hall with this ID");
            var movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(request.MovieId) ??
                throw new NotFoundException($"Not Found Movie with this ID");

            var endtime = request.StartTime.AddMinutes(movie.DurationMinutes);
            if (!await _showtimeRepo.ValidShowTime(null, request.HallId, request.StartTime, endtime))
                throw new BadRequestException($"This showtime overlaps with another showtime in the same hall");

            Showtime showtime = _showtimeMappers.ToEntity(request);
            await _unitOfWork.GetGenericRepo<Showtime>().AddAsync(showtime);
            await _unitOfWork.SaveChangesAsync();

            showtime.Movie = movie;
            showtime.Hall = hall;

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }

        public async Task<ApiResponse<bool>> DeleteShowtimeAsync(Guid showtimeId)
        {
            var specification = new ShowtimeWithTicketsSpecification(showtimeId);
            var showtime = _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification).Result ??
                throw new NotFoundException($"Not Found Showtime with this ID");
            if (showtime.Tickets.Any())
                throw new BadRequestException($"Cannot delete showtime with tickets sold");

            _unitOfWork.GetGenericRepo<Showtime>().Delete(showtime);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<ICollection<MapSeatsResponse>>> GetMapSeatAsync(Guid showtimeId)
        {
            var result = await _showtimeRepo.GetSeatMap(showtimeId) ??
                throw new NotFoundException($"Not Found Showtime with this ID");
            return ApiResponse<ICollection<MapSeatsResponse>>.Success(result);
        }

        public async Task<ApiResponse<ShowtimeResponse>> GetShowtimeAsync(Guid showtimeId)
        {
            var specification = new ShowtimeWithHallAndMovieSpecification(showtimeId);
            var showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification) ??
                throw new NotFoundException($"Not Found Showtime with this ID");

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }

        public async Task<ApiResponse<PagenatedResult<ShowtimeResponse>>> GetShowtimesAsync(ShowtimeFilter filter)
        {
            if (filter.PageIndex == null || filter.PageIndex <= 0) filter.PageIndex = 1;

            var specification = new ShowtimeFiltersSpecification(filter, filter.PageIndex.Value);
            var showtimes = await _unitOfWork.GetGenericRepo<Showtime>().GetAllAsync(specification);
            var dtos = _showtimeMappers.ToDtos(showtimes);

            var specificationForCount = new ShowtimeFiltersSpecification(filter);
            var totalCount = await _unitOfWork.GetGenericRepo<Showtime>().GetCountAsync(specificationForCount);

            return PagenatedResult<ShowtimeResponse>.Success(filter.PageIndex.Value, dtos.Count(), totalCount, dtos);
        }

        public async Task<ApiResponse<ShowtimeResponse>> UpdateShowtimeAsync(Guid showtimeId, UpdateShowtimeRequest request)
        {
            var specification = new ShowtimeWithTicketsSpecification(showtimeId);
            Showtime showtime = await _unitOfWork.GetGenericRepo<Showtime>().GetByIdAsync(specification) ??
                  throw new NotFoundException($"Not Found Showtime with this ID");

            if (showtime.Tickets.Any())
                throw new BadRequestException($"Cannot update showtime with tickets sold");

            Hall hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(request.HallId) ??
                throw new NotFoundException($"Not Found Hall with this ID");

            showtime.Movie = await _unitOfWork.GetGenericRepo<Movie>().GetByIdAsync(showtime.MovieId) ?? default!;

            var endtime = request.StartTime.AddMinutes(showtime.Movie.DurationMinutes);
            if (!await _showtimeRepo.ValidShowTime(null, request.HallId, request.StartTime, endtime))
                throw new BadRequestException($"This showtime overlaps with another showtime in the same hall");

            showtime.HallId = request.HallId;
            showtime.Price = request.Price;
            showtime.StartTime = request.StartTime;
            showtime.Hall = hall;
            _unitOfWork.GetGenericRepo<Showtime>().Update(showtime);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<ShowtimeResponse>.Success(_showtimeMappers.ToDto(showtime));
        }
    }
}