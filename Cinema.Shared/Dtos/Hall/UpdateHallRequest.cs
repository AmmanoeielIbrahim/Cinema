using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Hall
{
    public record UpdateHallRequest
    {
        public string Name { get; init; } = string.Empty;
        public int Capacity { get; init; }
        public HallType Type { get; init; }
    }
}