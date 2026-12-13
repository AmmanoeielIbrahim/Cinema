namespace Cinema.Core.Models
{
    public class Movie
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public Genre Genres { get; set; }
        public double AvgRating { get; set; }
        public int RatingsCount { get; set; }
        public string? PosterUrl { get; set; }
        public string? PromoUrl { get; set; }
        public bool IsActive { get; set; } = true;

        #region Relations

        public ICollection<Review> Reviews { get; set; } = [];
        public ICollection<Showtime> Showtimes { get; set; } = [];

        #endregion Relations
    }
}