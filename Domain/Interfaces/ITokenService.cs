using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>
/// Interface for token generation service following hexagonal architecture pattern
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Generates a JWT token for an employee
    /// </summary>
    string Generate(Employee employee);
}
