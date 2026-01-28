using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(string ipAddress);
}

