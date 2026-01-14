using Infrastructure.Security;

namespace Tests.Infrastructure.Security;

/// <summary>
/// Tests for BCryptPasswordHasher
/// </summary>
public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher;

    public BCryptPasswordHasherTests()
    {
        _hasher = new BCryptPasswordHasher();
    }

    [Fact]
    public void Hash_Should_Generate_Valid_Hash()
    {
        // Arrange
        var password = "MySecurePassword123!";

        // Act
        var hash = _hasher.Hash(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.NotEqual(password, hash);
        Assert.True(hash.Length > 50); // BCrypt hashes are typically 60 characters
    }

    [Fact]
    public void Hash_Should_Generate_Different_Hashes_For_Same_Password()
    {
        // Arrange
        var password = "MySecurePassword123!";

        // Act
        var hash1 = _hasher.Hash(password);
        var hash2 = _hasher.Hash(password);

        // Assert
        Assert.NotEqual(hash1, hash2); // BCrypt uses salt, so hashes should be different
    }

    [Fact]
    public void Verify_Should_Return_True_For_Correct_Password()
    {
        // Arrange
        var password = "MySecurePassword123!";
        var hash = _hasher.Hash(password);

        // Act
        var result = _hasher.Verify(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Verify_Should_Return_False_For_Incorrect_Password()
    {
        // Arrange
        var password = "MySecurePassword123!";
        var wrongPassword = "WrongPassword123!";
        var hash = _hasher.Hash(password);

        // Act
        var result = _hasher.Verify(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Verify_Should_Return_False_For_Empty_Password()
    {
        // Arrange
        var password = "MySecurePassword123!";
        var hash = _hasher.Hash(password);

        // Act
        var result = _hasher.Verify(string.Empty, hash);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("password123")]
    [InlineData("P@ssw0rd!")]
    [InlineData("VeryLongPassword123456789!@#$%")]
    [InlineData("short")]
    public void Hash_And_Verify_Should_Work_For_Various_Passwords(string password)
    {
        // Act
        var hash = _hasher.Hash(password);
        var result = _hasher.Verify(password, hash);

        // Assert
        Assert.True(result);
    }
}
