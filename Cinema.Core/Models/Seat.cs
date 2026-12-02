namespace Cinema.Core.Models
{
    public class Seat
    {
        public Guid Id { get; set; }
        public string RowLabel { get; set; } = string.Empty;
        public int SeatNumber { get; set; }
        public SeatType Type { get; set; }

        #region Relations

        public Guid HallId { get; set; }
        public Hall Hall { get; set; } = default!;
        public ICollection<Ticket> Tickets { get; set; } = [];

        #endregion Relations
    }
}