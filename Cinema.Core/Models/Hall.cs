using Cinema.Shared.Enums;

namespace Cinema.Core.Models
{
    public class Hall
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public HallType Type { get; set; }
    }
}