using Domain.Enums;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Infrastructure.Auth;

/// <summary>
/// Current user information extracted from JWT token following hexagonal architecture pattern
/// </summary>
public class CurrentUser : ICurrentUser
{
    public Guid Id { get; }
    public string Email { get; } = string.Empty;
    public Role Role { get; } = Role.Employee;
    public bool IsAuthenticated { get; }

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;

        IsAuthenticated = user?.Identity?.IsAuthenticated == true;

        if (!IsAuthenticated)
            return;

        var userId = user!.FindFirst(ClaimTypes.NameIdentifier)
                     ?? user.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userId is not null)
            Id = Guid.Parse(userId.Value);

        Email = user.FindFirst(ClaimTypes.Email)?.Value 
                ?? user.FindFirst(JwtRegisteredClaimNames.Email)?.Value 
                ?? string.Empty;

        var role = user.FindFirst(ClaimTypes.Role)?.Value;
        if (role is not null && Enum.TryParse<Role>(role, out var parsedRole))
            Role = parsedRole;
    }
}
