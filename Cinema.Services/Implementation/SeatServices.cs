using Cinema.Shared.Dtos.Seat;

namespace Cinema.Services.Implementation
{
    public class SeatServices(IUnitOfWork _unitOfWork, SeatMappers _mappers,
        ILogger<SeatServices> _logger, IHttpContextAccessor _httpContextAccessor) : ISeatServices
    {
        private void LogSeatAction(string action, Guid hallId, string details)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var userEmail = principal?.FindFirstValue(ClaimTypes.Email) ?? "Unknown";

            _logger.LogInformation(
                "Seat {Action} | HallId: {HallId} | Details: {Details} | ByUserId: {UserId} | ByUserEmail: {UserEmail} | At: {Timestamp}",
                action, hallId, details, userId, userEmail, DateTime.UtcNow);
        }
        private async Task<Seat> FindSeat(Guid seatId, CancellationToken cancellationToken)
            => await _unitOfWork.GetGenericRepo<Seat>().GetByIdAsync(seatId, cancellationToken)
            ?? throw new NotFoundException("Seat not found");

        public async Task<ApiResponse<bool>> CreateSeats(CreateSeatRequest request, CancellationToken cancellationToken = default)
        {
            var hall = await _unitOfWork.GetGenericRepo<Hall>()
                .GetByIdAsync(new HallFilterSpecification(request.HallId), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Hall not found");

            var existingRowSeats = await _unitOfWork.GetGenericRepo<Seat>()
                .GetAllAsync(new SeatsByHallAndRowSpecification(request.HallId, request.RowLabel), cancellationToken: cancellationToken);
            var existingNumbers = existingRowSeats.Select(s => s.SeatNumber).ToHashSet();

            var seatsToAdd = new List<Seat>();
            int existingSeatsCount = 0;

            for (int i = 0; i < request.NumberOfSeats; i++)
            {
                int seatNumber = request.StartFrom + i;
                if (existingNumbers.Contains(seatNumber))
                {
                    existingSeatsCount++;
                    continue;
                }

                seatsToAdd.Add(new Seat
                {
                    RowLabel = request.RowLabel,
                    SeatNumber = seatNumber,
                    Type = request.Type,
                    HallId = request.HallId
                });
            }

            if (seatsToAdd.Count > 0)
            {
                var currentHallSeatsCount = await _unitOfWork.GetGenericRepo<Seat>()
                    .GetCountAsync(new SeatGetAllSpecification(request.HallId), cancellationToken);

                if (currentHallSeatsCount + seatsToAdd.Count > hall.Capacity)
                    throw new ConflictException($"Adding {seatsToAdd.Count} seats exceeds hall capacity ({hall.Capacity})");

                await _unitOfWork.GetGenericRepo<Seat>().AddRangeAsync(seatsToAdd, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                LogSeatAction("Create", request.HallId, $"{seatsToAdd.Count} seats in row {request.RowLabel} (from {request.StartFrom})");
            }

            if (existingSeatsCount > 0)
                return ApiResponse<bool>.Success(true, $"Some seats already exist. {existingSeatsCount} seats were not created.");
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeleteSeat(Guid seatId, CancellationToken cancellationToken = default)
        {
            var seat = await FindSeat(seatId, cancellationToken);

            var hasTickets = await _unitOfWork.GetGenericRepo<Ticket>()
                .GetCountAsync(new TicketsBySeatSpecification(seatId), cancellationToken) > 0;
            if (hasTickets)
                throw new ConflictException("Cannot delete seat that has tickets");

            _unitOfWork.GetGenericRepo<Seat>().Delete(seat);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogSeatAction("Delete", seat.HallId, $"SeatId: {seat.Id}, Row: {seat.RowLabel}, Number: {seat.SeatNumber}");
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<SeatResponse>>> GetAllSeats(Guid hallId, int? pageIndex, CancellationToken cancellationToken = default)
        {
            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;

            var specification = new SeatGetAllSpecification(hallId, pageIndex.Value);
            var seats = await _unitOfWork.GetGenericRepo<Seat>().GetAllAsync(specification, cancellationToken: cancellationToken);
            var seatDtos = seats.Select(s => _mappers.ToDto(s)).ToList();

            var specificationCount = new SeatGetAllSpecification(hallId);
            var totalCount = await _unitOfWork.GetGenericRepo<Seat>().GetCountAsync(specificationCount, cancellationToken);

            return PagenatedResult<SeatResponse>.Success(pageIndex.Value, specification.Take, totalCount, seatDtos);
        }

        public async Task<ApiResponse<SeatResponse>> GetSeat(Guid seatId, CancellationToken cancellationToken = default)
        {
            var seat = await _unitOfWork.GetGenericRepo<Seat>()
                .GetByIdAsync(new SeatByIdSpecification(seatId), withTracking: false, cancellationToken)
                ?? throw new NotFoundException("Seat not found");

            var seatDto = _mappers.ToDto(seat);
            return ApiResponse<SeatResponse>.Success(seatDto);
        }

        public async Task<ApiResponse<SeatResponse>> UpdateSeat(Guid seatId, UpdateSeatRequest request, CancellationToken cancellationToken = default)
        {
            var seat = await FindSeat(seatId, cancellationToken);

            if (seat.RowLabel != request.RowLabel || seat.SeatNumber != request.SeatNumber)
            {
                var specification = new SeatCheckFullDataSpecification(seat.HallId, request.RowLabel, request.SeatNumber);
                bool foundSeat = (await _unitOfWork.GetGenericRepo<Seat>().GetCountAsync(specification, cancellationToken)) > 0;

                if (foundSeat)
                    throw new ConflictException("This seat already exists");
            }

            seat.RowLabel = request.RowLabel;
            seat.SeatNumber = request.SeatNumber;
            seat.Type = request.Type;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            LogSeatAction("Update", seat.HallId, $"SeatId: {seat.Id}, Row: {seat.RowLabel}, Number: {seat.SeatNumber}");

            var seatDto = _mappers.ToDto(seat);
            return ApiResponse<SeatResponse>.Success(seatDto);
        }
    }
}
