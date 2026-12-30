using Cinema.Shared.Dtos.Seat;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class SeatMappers
    {
        public partial SeatResponse ToDto(Seat model);
    }
}
