namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface ICleanupJobService
    {
        Task CleanupExpiredBookingsAsync(CancellationToken cancellationToken = default);

        Task CleanupExpiredRefreshTokensAsync(CancellationToken cancellationToken = default);
    }
}