namespace Cinema.Core.Models
{
    public class Hall
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public HallType Type { get; set; }
        public bool isActive { get; set; } = true;

        #region Relations

        public ICollection<Seat> Seats { get; set; } = [];
        public ICollection<Showtime> Showtimes { get; set; } = [];

        #endregion Relations
    }
}