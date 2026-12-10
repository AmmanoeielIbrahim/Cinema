using Cinema.Shared.Dtos.Hall;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IHallServices
    {
        Task<ApiResponse<HallResponse>> GetHall(Guid hallId);

        Task<ApiResponse<HallResponse>> CreateHall(CreateHallRequest request);

        Task<ApiResponse<HallResponse>> UpdateHall(Guid hallId, UpdateHallRequest request);

        Task<ApiResponse<bool>> DeleteHall(Guid hallId);

        Task<ApiResponse<PagenatedResult<HallResponse>>> GetAllHalls(int? pageIndex);
    }
}