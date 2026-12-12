using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Dtos.Showtime;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IShowtimeServices
    {
        Task<ApiResponse<ShowtimeResponse>> CreateShowtimesAsync(CreateShowtimeRequest request);

        Task<ApiResponse<ShowtimeResponse>> GetShowtimeAsync(Guid showtimeId);

        Task<ApiResponse<PagenatedResult<ShowtimeResponse>>> GetShowtimesAsync(ShowtimeFilter filter);

        Task<ApiResponse<bool>> DeleteShowtimeAsync(Guid showtimeId);

        Task<ApiResponse<ShowtimeResponse>> UpdateShowtimeAsync(Guid showtimeId, UpdateShowtimeRequest request);

        Task<ApiResponse<ICollection<MapSeatsResponse>>> GetMapSeatAsync(Guid showtimeId);
    }
}