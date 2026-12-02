namespace Cinema.Core.Models
{
    public class Showtime
    {
        public Guid Id { get; set; }
        public Guid MovieId { get; set; }
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
    }
}