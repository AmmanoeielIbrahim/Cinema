using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Hall
{
    public sealed record CreateHallRequest(string Name, int Capacity, HallType Type);
}