using Domain.Enums;
using Domain.Exceptions;
using Domain.Rules;

namespace Tests.Domain;

/// <summary>
/// Tests for Employee business rules
/// </summary>
public class EmployeeRulesTests
{
    #region Role Hierarchy Tests

    [Fact]
    public void ValidateRoleHierarchy_Should_Throw_When_User_Creates_Higher_Role()
    {
        // Arrange
        var currentUserRole = Role.Employee;
        var newEmployeeRole = Role.Leader;

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            EmployeeRules.ValidateRoleHierarchy(currentUserRole, newEmployeeRole)
        );

        Assert.Contains("do not have permission", exception.Message);
    }

    [Fact]
    public void ValidateRoleHierarchy_Should_Allow_When_Role_Is_Equal()
    {
        // Arrange
        var currentUserRole = Role.Leader;
        var newEmployeeRole = Role.Leader;

        // Act (should not throw)
        EmployeeRules.ValidateRoleHierarchy(currentUserRole, newEmployeeRole);

        // Assert
        Assert.True(true); // If we get here, no exception was thrown
    }

    [Fact]
    public void ValidateRoleHierarchy_Should_Allow_When_Role_Is_Lower()
    {
        // Arrange
        var currentUserRole = Role.Leader;
        var newEmployeeRole = Role.Employee;

        // Act (should not throw)
        EmployeeRules.ValidateRoleHierarchy(currentUserRole, newEmployeeRole);

        // Assert
        Assert.True(true); // If we get here, no exception was thrown
    }

    [Fact]
    public void ValidateRoleHierarchy_Should_Allow_Director_To_Create_Any_Role()
    {
        // Arrange
        var currentUserRole = Role.Director;

        // Act & Assert - Director can create any role
        EmployeeRules.ValidateRoleHierarchy(currentUserRole, Role.Employee);
        EmployeeRules.ValidateRoleHierarchy(currentUserRole, Role.Leader);
        EmployeeRules.ValidateRoleHierarchy(currentUserRole, Role.Director);
    }

    #endregion

    #region FirstName Validation Tests

    [Fact]
    public void ValidateFirstName_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateFirstName(string.Empty));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateFirstName("   "));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateFirstName(null!));
    }

    [Fact]
    public void ValidateFirstName_Should_Throw_When_Too_Short()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateFirstName("A"));
        Assert.Contains("at least 2 characters", exception.Message);
    }

    [Fact]
    public void ValidateFirstName_Should_Throw_When_Too_Long()
    {
        // Arrange
        var longName = new string('A', 51);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateFirstName(longName));
        Assert.Contains("at most 50 characters", exception.Message);
    }

    [Fact]
    public void ValidateFirstName_Should_Pass_When_Valid()
    {
        // Act (should not throw)
        EmployeeRules.ValidateFirstName("João");
        EmployeeRules.ValidateFirstName("Maria");
        EmployeeRules.ValidateFirstName(new string('A', 50)); // Max length
        EmployeeRules.ValidateFirstName("AB"); // Min length
    }

    #endregion

    #region LastName Validation Tests

    [Fact]
    public void ValidateLastName_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateLastName(string.Empty));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateLastName("   "));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateLastName(null!));
    }

    [Fact]
    public void ValidateLastName_Should_Throw_When_Too_Short()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateLastName("A"));
        Assert.Contains("at least 2 characters", exception.Message);
    }

    [Fact]
    public void ValidateLastName_Should_Throw_When_Too_Long()
    {
        // Arrange
        var longName = new string('A', 51);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateLastName(longName));
        Assert.Contains("at most 50 characters", exception.Message);
    }

    [Fact]
    public void ValidateLastName_Should_Pass_When_Valid()
    {
        // Act (should not throw)
        EmployeeRules.ValidateLastName("Silva");
        EmployeeRules.ValidateLastName("Santos");
    }

    #endregion

    #region Email Validation Tests

    [Fact]
    public void ValidateEmail_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail(string.Empty));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail("   "));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail(null!));
    }

    [Fact]
    public void ValidateEmail_Should_Throw_When_Invalid()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail("invalid-email"));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail("test@"));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateEmail("@test.com"));
    }

    [Fact]
    public void ValidateEmail_Should_Pass_When_Valid()
    {
        // Act (should not throw)
        EmployeeRules.ValidateEmail("test@example.com");
        EmployeeRules.ValidateEmail("user.name@domain.co.uk");
        EmployeeRules.ValidateEmail("test+tag@example.com");
    }

    #endregion

    #region Document Validation Tests

    [Fact]
    public void ValidateDocument_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument(string.Empty));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument("   "));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument(null!));
    }

    [Fact]
    public void ValidateDocument_Should_Throw_When_Invalid_Length()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument("1234567890")); // 10 digits
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument("123456789012")); // 12 digits
        Assert.Throws<DomainException>(() => EmployeeRules.ValidateDocument("123456789012345")); // 15 digits
    }

    [Fact]
    public void ValidateDocument_Should_Pass_When_Valid_CPF()
    {
        // Act (should not throw)
        EmployeeRules.ValidateDocument("12345678901"); // 11 digits
        EmployeeRules.ValidateDocument("123.456.789-01"); // With formatting
    }

    [Fact]
    public void ValidateDocument_Should_Pass_When_Valid_CNPJ()
    {
        // Act (should not throw)
        EmployeeRules.ValidateDocument("12345678901234"); // 14 digits
        EmployeeRules.ValidateDocument("12.345.678/0001-34"); // With formatting
    }

    #endregion

    #region BirthDate Validation Tests

    [Fact]
    public void ValidateBirthDate_Should_Throw_When_Future_Date()
    {
        // Arrange
        var futureDate = DateTime.UtcNow.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateBirthDate(futureDate));
        Assert.Contains("cannot be in the future", exception.Message);
    }

    [Fact]
    public void ValidateBirthDate_Should_Throw_When_Minor()
    {
        // Arrange
        var minorDate = DateTime.UtcNow.AddYears(-17);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateBirthDate(minorDate));
        Assert.Contains("at least 18 years", exception.Message);
    }

    [Fact]
    public void ValidateBirthDate_Should_Throw_When_Before_1900()
    {
        // Arrange
        var oldDate = new DateTime(1899, 12, 31);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidateBirthDate(oldDate));
        Assert.Contains("cannot be before 1900", exception.Message);
    }

    [Fact]
    public void ValidateBirthDate_Should_Pass_When_Valid()
    {
        // Act (should not throw)
        EmployeeRules.ValidateBirthDate(DateTime.UtcNow.AddYears(-25));
        EmployeeRules.ValidateBirthDate(DateTime.UtcNow.AddYears(-18)); // Exactly 18
        EmployeeRules.ValidateBirthDate(new DateTime(1990, 1, 1));
    }

    #endregion

    #region PasswordHash Validation Tests

    [Fact]
    public void ValidatePasswordHash_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => EmployeeRules.ValidatePasswordHash(string.Empty));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidatePasswordHash("   "));
        Assert.Throws<DomainException>(() => EmployeeRules.ValidatePasswordHash(null!));
    }

    [Fact]
    public void ValidatePasswordHash_Should_Throw_When_Too_Short()
    {
        // Arrange
        var shortHash = new string('A', 31);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => EmployeeRules.ValidatePasswordHash(shortHash));
        Assert.Contains("at least 32 characters", exception.Message);
    }

    [Fact]
    public void ValidatePasswordHash_Should_Pass_When_Valid()
    {
        // Arrange
        var validHash = new string('A', 32); // Min length
        var longHash = new string('A', 100);

        // Act (should not throw)
        EmployeeRules.ValidatePasswordHash(validHash);
        EmployeeRules.ValidatePasswordHash(longHash);
    }

    #endregion

    #region Role Validation Tests

    [Fact]
    public void ValidateRole_Should_Pass_When_Valid_Role()
    {
        // Act (should not throw)
        EmployeeRules.ValidateRole(Role.Employee);
        EmployeeRules.ValidateRole(Role.Leader);
        EmployeeRules.ValidateRole(Role.Director);
    }

    #endregion
}
