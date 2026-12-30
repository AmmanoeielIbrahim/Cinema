using Cinema.Shared.Dtos.Seat;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface ISeatServices
    {
        Task<ApiResponse<bool>> CreateSeats(CreateSeatRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<SeatResponse>> GetSeat(Guid seatId, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagenatedResult<SeatResponse>>> GetAllSeats(Guid hallId, int? pageIndex, CancellationToken cancellationToken = default);

        Task<ApiResponse<SeatResponse>> UpdateSeat(Guid seatId, UpdateSeatRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteSeat(Guid seatId, CancellationToken cancellationToken = default);
    }
}