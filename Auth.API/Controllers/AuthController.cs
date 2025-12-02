using Auth.API.Data.Repositories;
using Auth.API.DTOs;
using Auth.API.Models;
using Auth.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _repository;
    private readonly IJwtService _jwtService;

    public AuthController(IAuthRepository repository, IJwtService jwtService)
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        // Check if user exists
        if (await _repository.GetByEmailAsync(dto.Email) != null)
            return BadRequest("Email already exists");

        if (await _repository.GetByUsernameAsync(dto.Username) != null)
            return BadRequest("Username already exists");

        // Create user
        var user = new AuthUser
        {
            Email = dto.Email,
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        await _repository.CreateUserAsync(user);

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.Username);
        var refreshToken = _jwtService.GenerateRefreshToken();

        await _repository.CreateRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        return Ok(new AuthResponseDto(accessToken, refreshToken, user.Id, user.Email, user.Username));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var user = await _repository.GetByEmailAsync(dto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        if (!user.IsActive)
            return Unauthorized("Account is deactivated");

        // Update last login
        await _repository.UpdateLastLoginAsync(user.Id);

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.Username);
        var refreshToken = _jwtService.GenerateRefreshToken();

        await _repository.CreateRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        return Ok(new AuthResponseDto(accessToken, refreshToken, user.Id, user.Email, user.Username));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var storedToken = await _repository.GetRefreshTokenAsync(dto.RefreshToken);

        if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
            return Unauthorized("Invalid or expired refresh token");

        // Revoke old token
        await _repository.RevokeRefreshTokenAsync(storedToken.Id);

        var user = storedToken.User;

        // Generate new tokens
        var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.Username);
        var refreshToken = _jwtService.GenerateRefreshToken();

        await _repository.CreateRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        return Ok(new AuthResponseDto(accessToken, refreshToken, user.Id, user.Email, user.Username));
    }
}