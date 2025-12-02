namespace Auth.API.DTOs
{
    public record RegisterDto(string Email, string Username, string Password);
    public record LoginDto(string Email, string Password);
    public record RefreshTokenDto(string RefreshToken);
    public record AuthResponseDto(string AccessToken, string RefreshToken, Guid UserId, string Email, string Username);
}
