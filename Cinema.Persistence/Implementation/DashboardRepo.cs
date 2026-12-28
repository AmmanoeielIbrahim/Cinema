using Cinema.Shared.Dtos.Dashboard;
using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class DashboardRepo(ApplicationDbContext _dbContext) : IDashboardRepo
    {
        public async Task<decimal> GetRevenueByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
            => await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (e.PaidAt ?? e.CreatedAt) >= startDate
                    && (e.PaidAt ?? e.CreatedAt) < endDate)
                .SumAsync(e => e.Amount, cancellationToken);

        public async Task<decimal?> GetRevenueByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            var movieExists = await _dbContext.Movies.AsNoTracking().AnyAsync(m => m.Id == movieId, cancellationToken);
            if (!movieExists) return null;

            return await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (!startDate.HasValue || (e.PaidAt ?? e.CreatedAt) >= startDate.Value)
                    && (!endDate.HasValue || (e.PaidAt ?? e.CreatedAt) < endDate.Value))
                .SelectMany(e => e.Booking.Tickets)
                .Where(t => t.Showtime.MovieId == movieId)
                .SumAsync(t => t.Price, cancellationToken);
        }

        public async Task<int> GetTicketsSoldByDateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
            => await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (e.PaidAt ?? e.CreatedAt) >= startDate
                    && (e.PaidAt ?? e.CreatedAt) < endDate)
                .SelectMany(e => e.Booking.Tickets)
                .CountAsync(cancellationToken);

        public async Task<int?> GetTicketsSoldByMovieAsync(Guid movieId, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
        {
            var movieExists = await _dbContext.Movies.AsNoTracking().AnyAsync(m => m.Id == movieId, cancellationToken);
            if (!movieExists) return null;

            return await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (!startDate.HasValue || (e.PaidAt ?? e.CreatedAt) >= startDate.Value)
                    && (!endDate.HasValue || (e.PaidAt ?? e.CreatedAt) < endDate.Value))
                .SelectMany(e => e.Booking.Tickets)
                .CountAsync(t => t.Showtime.MovieId == movieId, cancellationToken);
        }

        public async Task<int> GetTotalCustomers(CancellationToken cancellationToken = default)
            => await (from ur in _dbContext.UserRoles.AsNoTracking()
                      join r in _dbContext.Roles.AsNoTracking() on ur.RoleId equals r.Id
                      where r.Name == "User"
                      select ur.UserId)
                .Distinct()
                .CountAsync(cancellationToken);

        public async Task<int> GetUpcomingShowtimes(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            return await _dbContext.Showtimes.AsNoTracking().CountAsync(e => e.StartTime >= now, cancellationToken);
        }

        public async Task<IReadOnlyList<TopMovieResponse>> GetTopMoviesAsync(DateTime startDate, DateTime endDate, int count, CancellationToken cancellationToken = default)
            => await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (e.PaidAt ?? e.CreatedAt) >= startDate
                    && (e.PaidAt ?? e.CreatedAt) < endDate)
                .SelectMany(e => e.Booking.Tickets)
                .GroupBy(t => new { t.Showtime.MovieId, t.Showtime.Movie.Title })
                .Select(g => new TopMovieResponse(
                    g.Key.MovieId,
                    g.Key.Title,
                    g.Count(),
                    g.Sum(t => t.Price)))
                .OrderByDescending(x => x.Revenue)
                .ThenByDescending(x => x.TicketsSold)
                .Take(count)
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<HallOccupancyResponse>> GetOccupancyRateAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            var rows = await _dbContext.Showtimes
                .AsNoTracking()
                .Where(s => s.StartTime >= startDate && s.StartTime < endDate)
                .Select(s => new
                {
                    s.HallId,
                    HallName = s.Hall.Name,
                    Capacity = s.Hall.Seats.Count,
                    TicketsSold = s.Tickets.Count(t => t.Booking.Status == BookingStatus.Completed)
                })
                .ToListAsync(cancellationToken);

            return rows
                .GroupBy(r => new { r.HallId, r.HallName })
                .Select(g =>
                {
                    var totalCapacity = g.Sum(x => x.Capacity);
                    var sold = g.Sum(x => x.TicketsSold);
                    var percent = totalCapacity == 0 ? 0 : Math.Round((double)sold * 100 / totalCapacity, 2);
                    return new HallOccupancyResponse(g.Key.HallId, g.Key.HallName, g.Count(), totalCapacity, sold, percent);
                })
                .OrderByDescending(x => x.OccupancyPercent)
                .ToList();
        }

        public async Task<CancellationsSummaryResponse> GetCancellationsAndRefundsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            var counts = await _dbContext.Bookings
                .AsNoTracking()
                .Where(b => b.CreatedAt >= startDate && b.CreatedAt < endDate)
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Total = g.Count(),
                    Cancelled = g.Count(b => b.Status == BookingStatus.Cancelled),
                    Refunded = g.Count(b => b.Status == BookingStatus.Refunded)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (counts is null || counts.Total == 0)
                return new CancellationsSummaryResponse(0, 0, 0, 0);

            var rate = Math.Round((double)(counts.Cancelled + counts.Refunded) * 100 / counts.Total, 2);
            return new CancellationsSummaryResponse(counts.Total, counts.Cancelled, counts.Refunded, rate);
        }

        public async Task<IReadOnlyList<RevenueChartPointResponse>> GetRevenueChartAsync(DateTime startDate, DateTime endDate, bool byMonth, CancellationToken cancellationToken = default)
        {
            var rows = await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (e.PaidAt ?? e.CreatedAt) >= startDate
                    && (e.PaidAt ?? e.CreatedAt) < endDate)
                .Select(e => new
                {
                    Date = e.PaidAt ?? e.CreatedAt,
                    e.Amount,
                    TicketsCount = e.Booking.Tickets.Count
                })
                .ToListAsync(cancellationToken);

            return rows
                .GroupBy(r => byMonth
                    ? new DateTime(r.Date.Year, r.Date.Month, 1, 0, 0, 0, DateTimeKind.Utc)
                    : new DateTime(r.Date.Year, r.Date.Month, r.Date.Day, 0, 0, 0, DateTimeKind.Utc))
                .OrderBy(g => g.Key)
                .Select(g => new RevenueChartPointResponse(
                    g.Key,
                    g.Sum(x => x.Amount),
                    g.Sum(x => x.TicketsCount)))
                .ToList();
        }

        public async Task<IReadOnlyList<PaymentMethodBreakdownResponse>> GetPaymentMethodsBreakdownAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
            => await _dbContext.Payments
                .AsNoTracking()
                .Where(e => e.Status == PaymentStatus.Success
                    && (e.PaidAt ?? e.CreatedAt) >= startDate
                    && (e.PaidAt ?? e.CreatedAt) < endDate)
                .GroupBy(e => e.Method)
                .Select(g => new PaymentMethodBreakdownResponse(
                    g.Key,
                    g.Count(),
                    g.Sum(e => e.Amount)))
                .OrderByDescending(x => x.TotalAmount)
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<PeakShowtimeResponse>> GetPeakShowtimesAsync(DateTime startDate, DateTime endDate, int count, CancellationToken cancellationToken = default)
        {
            var rows = await _dbContext.Showtimes
                .AsNoTracking()
                .Where(s => s.StartTime >= startDate && s.StartTime < endDate)
                .Select(s => new
                {
                    s.Id,
                    MovieTitle = s.Movie.Title,
                    HallName = s.Hall.Name,
                    s.StartTime,
                    Capacity = s.Hall.Seats.Count,
                    TicketsSold = s.Tickets.Count(t => t.Booking.Status == BookingStatus.Completed)
                })
                .OrderByDescending(x => x.TicketsSold)
                .Take(count)
                .ToListAsync(cancellationToken);

            return rows
                .Select(r => new PeakShowtimeResponse(
                    r.Id,
                    r.MovieTitle,
                    r.HallName,
                    r.StartTime,
                    r.TicketsSold,
                    r.Capacity,
                    r.Capacity == 0 ? 0 : Math.Round((double)r.TicketsSold * 100 / r.Capacity, 2)))
                .ToList();
        }
    }
}