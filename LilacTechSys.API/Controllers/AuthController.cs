using System.Security.Claims;
using LilacTechSys.API.DTOs;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;

    public AuthController(IUnitOfWork uow, ITokenService tokenService)
    {
        _uow = uow;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await _uow.AdminUsers.GetByUsernameOrEmailAsync(request.Username, ct);
        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid username or password."));
        }

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        _uow.AdminUsers.Update(user);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = new AuthUserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            }
        }, "Login successful."));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var user = await _uow.AdminUsers.GetByRefreshTokenAsync(request.RefreshToken, ct);
        if (user is null || !user.IsActive || user.RefreshTokenExpiry is null || user.RefreshTokenExpiry <= DateTime.UtcNow)
        {
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid or expired refresh token."));
        }

        var accessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        user.UpdatedAt = DateTime.UtcNow;

        _uow.AdminUsers.Update(user);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            User = new AuthUserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            }
        }, "Token refreshed."));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> Me(CancellationToken ct)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId))
        {
            return Unauthorized(ApiResponse<AuthUserDto>.Fail("Invalid user context."));
        }

        var user = await _uow.AdminUsers.GetByIdAsync(userId, ct);
        if (user is null || !user.IsActive)
        {
            return Unauthorized(ApiResponse<AuthUserDto>.Fail("User not found."));
        }

        return Ok(ApiResponse<AuthUserDto>.Ok(new AuthUserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role
        }));
    }
}
