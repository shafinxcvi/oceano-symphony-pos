using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OceanoSymphony.Api.Data;
using OceanoSymphony.Api.DTOs;
using OceanoSymphony.Api.Models;

namespace OceanoSymphony.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.FullName == request.Pin || (u.Pin == BCrypt.Net.BCrypt.HashPassword(request.Pin) && u.IsActive));

        // Try PIN match
        var users = await _db.Users.Where(u => u.IsActive).ToListAsync();
        user = users.FirstOrDefault(u => BCrypt.Net.BCrypt.Verify(request.Pin, u.Pin));

        if (user == null) return null;

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        return new LoginResponse(user.Id, user.FullName, user.Role, token, DateTime.UtcNow.AddDays(7));
    }

    public async Task<User?> ValidateTokenAsync(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out var validatedToken);

            var userId = int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return await _db.Users.FindAsync(userId);
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        return await _db.Users.Select(u => new UserDto(u.Id, u.FullName, u.Role, u.IsActive)).ToListAsync();
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        return user == null ? null : new UserDto(user.Id, user.FullName, user.Role, user.IsActive);
    }

    public async Task<UserDto> CreateUserAsync(string fullName, string pin, UserRole role)
    {
        var user = new User
        {
            FullName = fullName,
            Pin = BCrypt.Net.BCrypt.HashPassword(pin),
            Role = role,
            IsActive = true
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return new UserDto(user.Id, user.FullName, user.Role, user.IsActive);
    }

    public async Task<bool> UpdateUserAsync(int id, string? fullName, UserRole? role, bool? isActive)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return false;

        if (fullName != null) user.FullName = fullName;
        if (role.HasValue) user.Role = role.Value;
        if (isActive.HasValue) user.IsActive = isActive.Value;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePinAsync(int userId, string newPin)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return false;

        user.Pin = BCrypt.Net.BCrypt.HashPassword(newPin);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AdminChangePinAsync(int userId, string newPin)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return false;

        user.Pin = BCrypt.Net.BCrypt.HashPassword(newPin);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PinExistsAsync(string pin)
    {
        var users = await _db.Users.ToListAsync();
        return users.Any(u => BCrypt.Net.BCrypt.Verify(pin, u.Pin));
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
