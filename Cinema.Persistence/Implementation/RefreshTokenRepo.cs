using System.Security.Cryptography;
using System.Text;

namespace Cinema.Persistence.Implementation
{
    public class RefreshTokenRepo(ApplicationDbContext _dbContext) : IRefreshTokenRepo
    {
        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

        private static string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        public Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
            => _dbContext.RefreshTokens.Where(e => e.UserId == userId).ExecuteDeleteAsync(cancellationToken);

        public Task DeleteExpiredAsync(CancellationToken cancellationToken = default)
        => _dbContext.RefreshTokens.Where(e => e.ExpiresOnUtc < DateTime.UtcNow).ExecuteDeleteAsync(cancellationToken);

        public async Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            var hash = Hash(refreshToken);
            return await _dbContext.RefreshTokens.FirstOrDefaultAsync(e => e.Token == hash, cancellationToken);
        }

        public async Task AddRefreshToken(string refreshToken, Guid userId, CancellationToken cancellationToken = default)
        {
            var hash = Hash(refreshToken);
            var expires = DateTime.UtcNow.Add(Lifetime);
            var existing = await _dbContext.RefreshTokens.FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

            if (existing is null)
            {
                var newRefreshToken = new RefreshToken
                {
                    ExpiresOnUtc = expires,
                    Token = hash,
                    UserId = userId
                };
                await _dbContext.AddAsync(newRefreshToken, cancellationToken);
            }
            else
            {
                existing.Token = hash;
                existing.ExpiresOnUtc = expires;
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}