using Cinema.Core.Models;

namespace Cinema.Core.Abstractions
{
    public interface IRefreshTokenRepo
    {
        Task AddRefreshToken(string refreshToken, Guid userId, CancellationToken cancellationToken = default);

        Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

        Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

        Task DeleteExpiredAsync(CancellationToken cancellationToken = default);
    }
}