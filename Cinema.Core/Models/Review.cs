namespace Cinema.Core.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid MovieId { get; set; }
        public Guid UserId { get; set; }
        public int Ratting { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}