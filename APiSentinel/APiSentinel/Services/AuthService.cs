
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace APiSentinel.Services;

public class AuthService : IAuthService
{
    private readonly ApiMonitoringContext _context;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(
        ApiMonitoringContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        string email = model.Email.Trim().ToLowerInvariant();

        // Check whether the email is already registered.
        bool emailExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (emailExists)
            return false;

        // Generate a unique organization slug.
        string baseSlug = GenerateSlug(model.OrganizationName);
        string slug = baseSlug;
        int counter = 1;

        while (await _context.Organizations.AnyAsync(o => o.Slug == slug))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Create the user.
            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                IsSuperAdmin = false,
                IsActive = true
            };

            // Hash the password.
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                model.Password
            );

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create the organization.
            var organization = new Organization
            {
                Name = model.OrganizationName.Trim(),
                Slug = slug,
                Status = "ACTIVE",
                CreatedAt = DateTime.UtcNow
            };

            _context.Organizations.Add(organization);
            await _context.SaveChangesAsync();

            // Connect the user to the organization as OWNER.
            var membership = new Membership
            {
                UserId = user.Id,
                OrganizationId = organization.Id,
                Role = "OWNER",
                JoinedAt = DateTime.UtcNow
            };

            _context.Memberships.Add(membership);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<string?> LoginAsync(LoginViewModel model)
    {
        string email = model.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .Include(u => u.Memberships)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !user.IsActive)
            return null;

        var verification = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            model.Password
        );

        if (verification == PasswordVerificationResult.Failed)
            return null;

        var membership = user.Memberships.FirstOrDefault();

        if (membership == null)
            return null;

        return GenerateJwtToken(user, membership);
    }

    private string GenerateJwtToken(User user, Membership membership)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        string key = jwtSettings["Key"]
            ?? throw new InvalidOperationException("JWT Key is missing.");

        string issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer is missing.");

        string audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException("JWT Audience is missing.");

        int duration = int.Parse(
            jwtSettings["DurationInMinutes"] ?? "60"
        );

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, membership.Role),
            new Claim("OrganizationId", membership.OrganizationId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(duration),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateSlug(string value)
    {
        string slug = value.Trim().ToLowerInvariant();

        slug = System.Text.RegularExpressions.Regex.Replace(
            slug,
            @"[^a-z0-9]+",
            "-"
        );

        return slug.Trim('-');
    }
}
