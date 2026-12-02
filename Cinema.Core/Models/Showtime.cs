namespace Cinema.Core.Models
{
    public class Showtime
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }

        #region Relations

        public Guid MovieId { get; set; }
        public Movie Movie { get; set; } = default!;
        public Guid HallId { get; set; }
        public Hall Hall { get; set; } = default!;

        public ICollection<Ticket> Tickets { get; set; } = [];

        #endregion Relations
    }
}