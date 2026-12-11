using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Pharmacy.API.DTOs.Auth;
using Pharmacy.API.Models;
using Pharmacy.API.Repositories.Interfaces;
using Pharmacy.API.Services.Interfaces;

namespace Pharmacy.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        return CreateUserWithRoleAsync(dto, UserRoles.Customer);
    }

    public Task<AuthResponseDto> RegisterStaffAsync(RegisterStaffDto dto)
    {
        return CreateUserWithRoleAsync(dto, dto.Role);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt.");
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        _logger.LogInformation("User {UserId} logged in with role {Role}.", user.UserId, user.Role);
        return BuildAuthResponse(user);
    }

    public async Task<UserProfileDto> GetProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        return MapToProfile(user);
    }

    private async Task<AuthResponseDto> CreateUserWithRoleAsync(RegisterDto dto, string role)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(normalizedEmail))
            throw new InvalidOperationException("An account with this email already exists.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone?.Trim(),
            Address = dto.Address?.Trim(),
            Role = role,
            LoyaltyPoints = 0,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userRepository.CreateAsync(user);
        _logger.LogInformation("Created user {UserId} with role {Role}.", created.UserId, created.Role);

        return BuildAuthResponse(created);
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var jwtSection = _configuration.GetSection("JwtSettings");
        var jwtKey = jwtSection["Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("JwtSettings:Key is not configured.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var parsed) ? parsed : 120;
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            User = MapToProfile(user)
        };
    }

    private static UserProfileDto MapToProfile(User user) => new()
    {
        UserId = user.UserId,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        Address = user.Address,
        Role = user.Role,
        LoyaltyPoints = user.LoyaltyPoints,
        CreatedAt = user.CreatedAt
    };
}
