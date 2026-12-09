using Cinema.Shared.Dtos.Hall;
using Riok.Mapperly.Abstractions;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class HallMappers
    {
        public partial Hall ToEntity(CreateHallRequest request);

        public partial HallResponse ToDto(Hall model);

        public partial IEnumerable<HallResponse> ToDtos(IEnumerable<Hall> models);
    }
}