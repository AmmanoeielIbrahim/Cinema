using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class ShowtimeRepo(ApplicationDbContext _dbContext) : IShowtimeRepo
    {
        public async Task<ICollection<MapSeatsResponse>?> GetSeatMap(Guid showtimeId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var showtime = await _dbContext.Showtimes.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == showtimeId, cancellationToken);
            if (showtime == null) return null;

            var taken = await _dbContext.Tickets.AsNoTracking()
                .Where(e => e.ShowtimeId == showtimeId && (e.Booking.Status == BookingStatus.Completed ||
                (e.Booking.Status == BookingStatus.Pending && e.Booking.ExpiresAt > now)))
                .Select(e => new { e.SeatId, e.Booking.Status })
                .ToDictionaryAsync(x => x.SeatId, x => x.Status, cancellationToken);

            var seats = await _dbContext.Seats.AsNoTracking()
                .Where(s => s.HallId == showtime.HallId)
                .OrderBy(s => s.RowLabel).ThenBy(s => s.SeatNumber)
                .ToListAsync(cancellationToken);

            return seats.Select(s => new MapSeatsResponse
            {
                Seat = new SeatResponse
                {
                    Id = s.Id,
                    RowLabel = s.RowLabel,
                    SeatNumber = s.SeatNumber,
                    Type = s.Type
                },
                IsAvailable = !taken.ContainsKey(s.Id)
            }).ToList();
        }

        public async Task<bool> ValidShowTime(Guid? id, Guid HallId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
            => !await _dbContext.Showtimes.AsNoTracking()
                .AnyAsync(s => s.HallId == HallId && s.Id != id
                    && startTime < s.StartTime.AddMinutes(s.Movie.DurationMinutes)
                    && endTime > s.StartTime, cancellationToken);
    }
}