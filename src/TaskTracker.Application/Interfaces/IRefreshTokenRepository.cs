using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId);
    Task RevokeAllUserTokensAsync(Guid userId, string revokedByIp);
}


