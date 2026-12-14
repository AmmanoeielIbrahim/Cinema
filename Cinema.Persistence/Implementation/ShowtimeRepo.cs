using Cinema.Shared.Dtos.Seat;
using Cinema.Shared.Enums;

namespace Cinema.Persistence.Implementation
{
    public class ShowtimeRepo(ApplicationDbContext _dbContext) : IShowtimeRepo
    {
        public async Task<ICollection<MapSeatsResponse>> GetSeatMap(Guid showtimeId)
        {
            var now = DateTime.UtcNow;

            var showtime = await _dbContext.Showtimes.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == showtimeId);
            if (showtime == null) return new List<MapSeatsResponse>();

            var taken = await _dbContext.Tickets.AsNoTracking()
                .Where(e => e.ShowTimeId == showtimeId && (e.Booking.Status == BookingStatus.Completed ||
                (e.Booking.Status == BookingStatus.Pending && e.Booking.ExpiresAt > now)))
                .Select(e => new { e.SeatId, e.Booking.Status })
                .ToDictionaryAsync(x => x.SeatId, x => x.Status);

            var seats = await _dbContext.Seats.AsNoTracking()
                .Where(s => s.HallId == showtime.HallId)
                .OrderBy(s => s.RowLabel).ThenBy(s => s.SeatNumber)
                .ToListAsync();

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

        public Task<bool> ValidShowTime(Guid? id, Guid HallId, DateTime startTime, DateTime endTime)
            => _dbContext.Showtimes.Where(s => s.HallId == HallId && s.Id != id
                && (startTime > s.StartTime.AddMinutes(150) || endTime < s.StartTime)).AnyAsync();
    }
}