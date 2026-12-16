using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class ReviewRepo(ApplicationDbContext _dbContext) : IReviewRepo
    {
        public async Task<bool> HaveAtLeastBooking(Guid userId)
           => await _dbContext.Users.AsNoTracking().AnyAsync(e => e.Id == userId &&
            e.Bookings.Any(b => b.Status == BookingStatus.Completed));
    }
}