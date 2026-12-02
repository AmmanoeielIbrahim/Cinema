namespace Cinema.Core.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        #region Relations

        public Guid MovieId { get; set; }
        public Movie Movie { get; set; } = default!;
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        #endregion Relations
    }
}