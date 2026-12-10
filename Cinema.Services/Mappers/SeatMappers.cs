using Cinema.Shared.Dtos.Seat;
using Riok.Mapperly.Abstractions;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class SeatMappers
    {
        public partial SeatResponse ToDto(Seat model);
    }
}