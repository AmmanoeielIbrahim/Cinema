using Cinema.Shared.Dtos.Hall;

namespace Cinema.Services.Implementation
{
    public class HallServices(IUnitOfWork _unitOfWork, HallMappers _mappers) : IHallServices
    {
        private async Task<Hall> FindHall(Guid hallId)
        {
            var hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(hallId);
            if (hall is null || !hall.isActive)
                throw new NotFoundException("Hall not found");
            return hall;
        }

        public async Task<ApiResponse<HallResponse>> CreateHall(CreateHallRequest request)
        {
            Hall hall = _mappers.ToEntity(request);
            await _unitOfWork.GetGenericRepo<Hall>().AddAsync(hall);
            await _unitOfWork.SaveChanagesAsync();

            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteHall(Guid hallId)
        {
            Hall hall = await FindHall(hallId);
            hall.isActive = false;
            _unitOfWork.GetGenericRepo<Hall>().Update(hall);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<HallResponse>>> GetAllHalls(int? pageIndex)
        {
            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;
            var specification = new HallFilterSpecification(pageIndex.Value);
            var halls = await _unitOfWork.GetGenericRepo<Hall>().GetAllAsync(specification);

            var specificationCount = new HallFilterSpecification();
            var totalCount = await _unitOfWork.GetGenericRepo<Hall>().GetCountAsync(specificationCount);

            var dtos = _mappers.ToDtos(halls);
            return PagenatedResult<HallResponse>.Success(pageIndex.Value, dtos.Count(), totalCount, dtos);
        }

        public async Task<ApiResponse<HallResponse>> GetHall(Guid hallId)
        {
            Hall hall = await FindHall(hallId);
            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }

        public async Task<ApiResponse<HallResponse>> UpdateHall(Guid hallId, UpdateHallRequest request)
        {
            Hall hall = await FindHall(hallId);
            hall.Name = request.Name;
            hall.Capacity = request.Capacity;
            hall.Type = request.Type;

            _unitOfWork.GetGenericRepo<Hall>().Update(hall);
            await _unitOfWork.SaveChanagesAsync();

            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }
    }
}