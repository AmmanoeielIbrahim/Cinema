using Cinema.Shared.Dtos.Hall;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IHallServices
    {
        Task<ApiResponse<HallResponse>> GetHall(Guid hallId, CancellationToken cancellationToken = default);

        Task<ApiResponse<HallResponse>> CreateHall(CreateHallRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<HallResponse>> UpdateHall(Guid hallId, UpdateHallRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteHall(Guid hallId, CancellationToken cancellationToken = default);

        Task<ApiResponse<PagenatedResult<HallResponse>>> GetAllHalls(int? pageIndex, CancellationToken cancellationToken = default);
    }
}