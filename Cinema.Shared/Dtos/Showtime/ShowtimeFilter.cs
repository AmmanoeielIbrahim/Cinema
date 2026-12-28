using Cinema.Shared.Enums;

namespace Cinema.Shared.Dtos.Showtime
{
    public sealed class ShowtimeFilter()
    {
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public decimal MaximumPrice { get; set; } = 999m;
        public string MovieName { get; set; } = string.Empty;
        public HallType? HallType { get; set; }
        public Genre? MovieTypes { get; set; }
        public int? PageIndex { get; set; } = 1;
    }
}