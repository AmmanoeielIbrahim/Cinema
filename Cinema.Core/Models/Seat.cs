using Cinema.Shared.Enums;

namespace Cinema.Core.Models
{
    public class Seat
    {
        public Guid Id { get; set; }
        public Guid HallId { get; set; }
        public string RowLabel { get; set; } = string.Empty;
        public int SeatNumber { get; set; }
        public SeatType Type { get; set; }
    }
}