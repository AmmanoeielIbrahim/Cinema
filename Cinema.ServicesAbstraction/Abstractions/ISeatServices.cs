using Cinema.Shared.Dtos.Seat;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface ISeatServices
    {
        Task<ApiResponse<bool>> CreateSeats(CreateSeatRequest request);

        Task<ApiResponse<SeatResponse>> GetSeat(Guid seatId);

        Task<ApiResponse<PagenatedResult<SeatResponse>>> GetAllSeats(Guid hallId, int? pageIndex);

        Task<ApiResponse<SeatResponse>> UpdateSeat(Guid seatId, UpdateSeatRequest request);

        Task<ApiResponse<bool>> DeleteSeat(Guid seatId);
    }
}