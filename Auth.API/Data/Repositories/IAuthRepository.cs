using Auth.API.Models;

namespace Auth.API.Data.Repositories;

public interface IAuthRepository
{
    Task<AuthUser?> GetByEmailAsync(string email);
    Task<AuthUser?> GetByUsernameAsync(string username);
    Task<AuthUser> CreateUserAsync(AuthUser user);
    Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken token);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
    Task RevokeRefreshTokenAsync(Guid tokenId);
    Task UpdateLastLoginAsync(Guid userId);
}