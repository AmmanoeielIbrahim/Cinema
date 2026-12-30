using Cinema.Shared.Dtos.User;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class UserMappers
    {
        public partial User ToEntity(RegisterRequest request);

        public partial ProfileResponse ToDto(User user);
    }
}
