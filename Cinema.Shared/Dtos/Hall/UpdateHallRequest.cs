using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Hall
{
    public sealed record UpdateHallRequest(string Name, int Capacity, HallType Type);
}