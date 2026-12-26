using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class DashboardRepo(ApplicationDbContext _dbContext) : IDashboardRepo
    {
        public async Task<decimal> GetRevenueByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
            => await _dbContext.Payments.Where(e => e.Status == PaymentStatus.Success
            && e.CreatedAt >= startDate && e.CreatedAt <= endDate).SelectMany(e => e.Booking.Tickets).SumAsync(t => t.Price);

        public async Task<decimal?> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            var movieExists = await _dbContext.Movies.AnyAsync(m => m.Id == movieId);
            if (!movieExists) return null;

            return await _dbContext.Payments.Where(e => e.Status == PaymentStatus.Success
                 && (!startDate.HasValue || e.CreatedAt >= startDate.Value)
                 && (!endDate.HasValue || e.CreatedAt <= endDate.Value))
                 .SelectMany(e => e.Booking.Tickets).Where(e => e.Showtime.MovieId == movieId)
                 .SumAsync(t => t.Price);
        }

        public async Task<int> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
            => await _dbContext.Payments.Where(e => e.Status == PaymentStatus.Success
            && e.CreatedAt >= startDate && e.CreatedAt <= endDate).SelectMany(e => e.Booking.Tickets).CountAsync();

        public async Task<int?> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            var movieExists = await _dbContext.Movies.AnyAsync(m => m.Id == movieId);
            if (!movieExists) return null;

            return await _dbContext.Payments.Where(e => e.Status == PaymentStatus.Success
                 && (!startDate.HasValue || e.CreatedAt >= startDate.Value)
                 && (!endDate.HasValue || e.CreatedAt <= endDate.Value))
                 .SelectMany(e => e.Booking.Tickets).CountAsync(e => e.Showtime.MovieId == movieId);
        }

        public async Task<int> GetTotalCustomers(CancellationToken cancellationToken = default)
            => await _dbContext.Users.CountAsync();

        public async Task<int> GetUpcomingShowtimes(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            return await _dbContext.Showtimes.CountAsync(e => e.StartTime >= now);
        }
    }
}