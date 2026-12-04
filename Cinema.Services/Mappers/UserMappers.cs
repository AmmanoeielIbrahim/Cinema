using Cinema.Core.Models;
using Cinema.Shared.Dtos.User;
using Riok.Mapperly.Abstractions;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class UserMappers
    {
        public partial User ToEntity(RegisterRequest request);

        public partial ProfileResponse ToDto(User user);
    }
}