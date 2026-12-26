using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IShowtimeServices
    {
        Task<ApiResponse<ShowtimeResponse>> CreateShowtimesAsync(CreateShowtimeRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<ShowtimeResponse>> GetShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagenatedResult<ShowtimeResponse>>> GetShowtimesAsync(ShowtimeFilter filter, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken = default);

        Task<ApiResponse<ShowtimeResponse>> UpdateShowtimeAsync(Guid showtimeId, UpdateShowtimeRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<ICollection<MapSeatsResponse>>> GetMapSeatAsync(Guid showtimeId, CancellationToken cancellationToken = default);
    }
}