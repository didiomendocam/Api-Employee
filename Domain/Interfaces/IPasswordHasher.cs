namespace Domain.Interfaces;

/// <summary>
/// Interface for password hashing service following hexagonal architecture pattern
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a password
    /// </summary>
    string Hash(string password);

    /// <summary>
    /// Verifies a password against a hash
    /// </summary>
    bool Verify(string password, string hash);
}
