using Microsoft.AspNetCore.Identity;

namespace Cinema.Core.Models
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string? PhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateOnly BirthDate { get; set; }

        #region Relations

        public ICollection<Booking> Bookings { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];

        #endregion Relations
    }
}