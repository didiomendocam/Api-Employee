using Domain.Enums;

namespace Domain.Interfaces;

/// <summary>
/// Interface for current user information following hexagonal architecture pattern
/// </summary>
public interface ICurrentUser
{
    Guid Id { get; }
    string Email { get; }
    Role Role { get; }
    bool IsAuthenticated { get; }
}
