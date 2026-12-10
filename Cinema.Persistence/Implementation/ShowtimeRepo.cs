namespace Cinema.Persistence.Implementation
{
    public class ShowtimeRepo(ApplicationDbContext _dbContext) : IShowtimeRepo
    {
        public Task<bool> ValidShowTime(Guid? id, Guid HallId, DateTime startTime, DateTime endTime)
            => _dbContext.Showtimes.Where(s => s.HallId == HallId && s.Id != id
                && (startTime > s.StartTime.AddMinutes(150) || endTime < s.StartTime)).AnyAsync();
    }
}