namespace Auth.API.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(Guid userId, string email, string username);
        string GenerateRefreshToken();
    }
}
