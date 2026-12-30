using Cinema.Shared.Dtos.Hall;

namespace Cinema.Services.Implementation
{
    public class HallServices(IUnitOfWork _unitOfWork, HallMappers _mappers,
        ILogger<HallServices> _logger, IHttpContextAccessor _httpContextAccessor) : IHallServices
    {
        private void LogHallAction(string action, Guid hallId, string name)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var userEmail = principal?.FindFirstValue(ClaimTypes.Email) ?? "Unknown";

            _logger.LogInformation(
                "Hall {Action} | HallId: {HallId} | Name: {Name} | ByUserId: {UserId} | ByUserEmail: {UserEmail} | At: {Timestamp}",
                action, hallId, name, userId, userEmail, DateTime.UtcNow);
        }
        private async Task<Hall> FindHall(Guid hallId, CancellationToken cancellationToken)
        {
            var hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(hallId, cancellationToken);
            if (hall is null || !hall.IsActive)
                throw new NotFoundException("Hall not found");
            return hall;
        }

        public async Task<ApiResponse<HallResponse>> CreateHall(CreateHallRequest request, CancellationToken cancellationToken = default)
        {
            Hall hall = _mappers.ToEntity(request);
            await _unitOfWork.GetGenericRepo<Hall>().AddAsync(hall, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogHallAction("Create", hall.Id, hall.Name);

            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }

        public async Task<ApiResponse<bool>> DeleteHall(Guid hallId, CancellationToken cancellationToken = default)
        {
            Hall hall = await FindHall(hallId, cancellationToken);

            var hasUpcomingShowtimes = await _unitOfWork.GetGenericRepo<Showtime>()
                .GetCountAsync(new UpcomingShowtimesByHallSpecification(hallId, DateTime.UtcNow), cancellationToken) > 0;

            if (hasUpcomingShowtimes)
                throw new ConflictException("Cannot delete hall with upcoming showtimes");

            hall.IsActive = false;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogHallAction("Delete", hall.Id, hall.Name);
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<HallResponse>>> GetAllHalls(int? pageIndex, CancellationToken cancellationToken = default)
        {
            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;
            var specification = new HallFilterSpecification(pageIndex.Value);
            var halls = await _unitOfWork.GetGenericRepo<Hall>().GetAllAsync(specification, cancellationToken: cancellationToken);

            var specificationCount = new HallFilterSpecification();
            var totalCount = await _unitOfWork.GetGenericRepo<Hall>().GetCountAsync(specificationCount, cancellationToken);

            var dtos = _mappers.ToDtos(halls);
            return PagenatedResult<HallResponse>.Success(pageIndex.Value, specification.Take, totalCount, dtos);
        }

        public async Task<ApiResponse<HallResponse>> GetHall(Guid hallId, CancellationToken cancellationToken = default)
        {
            var specification = new HallFilterSpecification(hallId);
            var hall = await _unitOfWork.GetGenericRepo<Hall>().GetByIdAsync(specification, withTracking: false, cancellationToken);
            if (hall is null)
                throw new NotFoundException("Hall not found");

            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }

        public async Task<ApiResponse<HallResponse>> UpdateHall(Guid hallId, UpdateHallRequest request, CancellationToken cancellationToken = default)
        {
            Hall hall = await FindHall(hallId, cancellationToken);
            hall.Name = request.Name;
            hall.Capacity = request.Capacity;
            hall.Type = request.Type;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogHallAction("Update", hall.Id, hall.Name);

            var dto = _mappers.ToDto(hall);
            return ApiResponse<HallResponse>.Success(dto);
        }
    }
}
