using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LoanManagement.Application.DTOs.Requests;
using LoanManagement.Application.DTOs.Responses;
using LoanManagement.Application.Exceptions;
using LoanManagement.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LoanManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    // Hardcoded for demo — in production, use Identity or a user store
    private static readonly Dictionary<string, string> _users = new()
    {
        { "admin", "admin123" },
        { "user", "user123" }
    };

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (!_users.TryGetValue(request.Username, out var pwd) || pwd != request.Password)
            throw new BusinessRuleException("Invalid username or password.");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(8);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: new[] { new Claim(ClaimTypes.Name, request.Username) },
            expires: expires,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Task.FromResult(new AuthResponse(tokenString, expires));
    }
}
