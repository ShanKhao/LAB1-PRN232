using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels;
using PRN232.LMS.Services.ResponseModels;

namespace PRN232.LMS.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IConfiguration  _config;

    public AuthService(IUserRepository userRepo, IConfiguration config)
    {
        _userRepo = userRepo;
        _config   = config;
    }

    // ─── Login ────────────────────────────────────────────────────────────────

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username)
            ?? throw new UnauthorizedAccessException("Invalid username or password.");

        // Verify BCrypt password
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        var accessToken  = GenerateJwtToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user.UserId);
        var expiryMin    = int.Parse(_config["JWT:ExpiryMinutes"] ?? "60");

        return new AuthResponse
        {
            AccessToken  = accessToken,
            RefreshToken = refreshToken.Token,
            ExpiresIn    = expiryMin * 60,
            Role         = user.Role,
            Username     = user.Username
        };
    }

    // ─── Refresh Token ────────────────────────────────────────────────────────

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var storedToken = await _userRepo.GetRefreshTokenAsync(request.RefreshToken)
            ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (storedToken.ExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token has expired.");

        // Revoke old token
        await _userRepo.RevokeRefreshTokenAsync(request.RefreshToken);

        var user         = storedToken.User;
        var accessToken  = GenerateJwtToken(user);
        var newRefresh   = await CreateRefreshTokenAsync(user.UserId);
        var expiryMin    = int.Parse(_config["JWT:ExpiryMinutes"] ?? "60");

        return new AuthResponse
        {
            AccessToken  = accessToken,
            RefreshToken = newRefresh.Token,
            ExpiresIn    = expiryMin * 60,
            Role         = user.Role,
            Username     = user.Username
        };
    }

    // ─── Revoke Token ─────────────────────────────────────────────────────────

    public async Task RevokeTokenAsync(RevokeTokenRequest request)
    {
        var storedToken = await _userRepo.GetRefreshTokenAsync(request.RefreshToken)
            ?? throw new InvalidOperationException("Token not found.");

        await _userRepo.RevokeRefreshTokenAsync(request.RefreshToken);
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private string GenerateJwtToken(User user)
    {
        var secretKey = _config["JWT:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is not configured.");

        var key        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds      = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiryMin  = int.Parse(_config["JWT:ExpiryMinutes"] ?? "60");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Role,              user.Role),
            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            issuer:             _config["JWT:Issuer"],
            audience:           _config["JWT:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(expiryMin),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<RefreshToken> CreateRefreshTokenAsync(int userId)
    {
        var expiryDays = int.Parse(_config["JWT:RefreshTokenExpiryDays"] ?? "7");
        var token = new RefreshToken
        {
            UserId    = userId,
            Token     = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepo.AddRefreshTokenAsync(token);
        return token;
    }
}
