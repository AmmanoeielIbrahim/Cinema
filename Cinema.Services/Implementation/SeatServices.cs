using Cinema.Shared.Dtos.Seat;

namespace Cinema.Services.Implementation
{
    public class SeatServices(IUnitOfWork _unitOfWork, SeatMappers _mappers) : ISeatServices
    {
        private async Task<Seat> FindSeat(Guid seatId)
            => await _unitOfWork.GetGenericRepo<Seat>().GetByIdAsync(seatId)
            ?? throw new NotFoundException("Seat not found");

        public async Task<ApiResponse<bool>> CreateSeats(CreateSeatRequest request)
        {
            int startSeatNumber = request.StartFrom;
            int existingSeatsCount = 0;
            for (int i = 0; i < request.NumberOfSeats; i++)
            {
                var seat = new Seat
                {
                    RowLabel = request.RowLabel,
                    SeatNumber = startSeatNumber + i,
                    Type = request.Type,
                    HallId = request.HallId
                };
                var specification = new SeatCheckFullDataSpecification(request.HallId, request.RowLabel, startSeatNumber + i);
                bool foundSeat = (await _unitOfWork.GetGenericRepo<Seat>().GetCountAsync(specification)) > 0;

                if (!foundSeat)
                    await _unitOfWork.GetGenericRepo<Seat>().AddAsync(seat);
                else
                    existingSeatsCount++;
            }

            await _unitOfWork.SaveChanagesAsync();

            if (existingSeatsCount > 0)
                return ApiResponse<bool>.Success(true, $"Some seats already exist. {existingSeatsCount} seats were not created.");
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeleteSeat(Guid seatId)
        {
            var seat = await FindSeat(seatId);
            _unitOfWork.GetGenericRepo<Seat>().Delete(seat);
            await _unitOfWork.SaveChanagesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<PagenatedResult<SeatResponse>>> GetAllSeats(Guid hallId, int? pageIndex)
        {
            if (pageIndex is null || pageIndex <= 0) pageIndex = 1;

            var specification = new SeatGetAllSpecification(hallId, pageIndex.Value);
            var seats = await _unitOfWork.GetGenericRepo<Seat>().GetAllAsync(specification);
            var seatDtos = seats.Select(s => _mappers.ToDto(s)).ToList();

            var specificationCount = new SeatGetAllSpecification(hallId);
            var totalCount = await _unitOfWork.GetGenericRepo<Seat>().GetCountAsync(specificationCount);

            return PagenatedResult<SeatResponse>.Success(pageIndex.Value, seatDtos.Count, totalCount, seatDtos);
        }

        public async Task<ApiResponse<SeatResponse>> GetSeat(Guid seatId)
        {
            var seat = await FindSeat(seatId);
            var seatDto = _mappers.ToDto(seat);
            return ApiResponse<SeatResponse>.Success(seatDto);
        }

        public async Task<ApiResponse<SeatResponse>> UpdateSeat(Guid seatId, UpdateSeatRequest request)
        {
            var seat = await FindSeat(seatId);

            var specification = new SeatCheckFullDataSpecification(seat.HallId, request.RowLabel, request.SeatNumber);
            bool foundSeat = (await _unitOfWork.GetGenericRepo<Seat>().GetCountAsync(specification)) > 0;

            if (foundSeat)
                throw new BadRequestException("This seat already exists");

            seat.RowLabel = request.RowLabel;
            seat.SeatNumber = request.SeatNumber;
            seat.Type = request.Type;

            _unitOfWork.GetGenericRepo<Seat>().Update(seat);
            await _unitOfWork.SaveChanagesAsync();

            var seatDto = _mappers.ToDto(seat);
            return ApiResponse<SeatResponse>.Success(seatDto);
        }
    }
}