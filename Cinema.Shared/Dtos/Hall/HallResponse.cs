using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Hall
{
    public sealed record HallResponse(
        Guid Id,
        string Name,
        int Capacity,
        HallType Type);
}