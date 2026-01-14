using Domain.Exceptions;
using Domain.Rules;

namespace Tests.Domain;

/// <summary>
/// Tests for Phone business rules
/// </summary>
public class PhoneRulesTests
{
    [Fact]
    public void ValidateNumber_Should_Throw_When_Empty()
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => PhoneRules.ValidateNumber(string.Empty));
        Assert.Throws<DomainException>(() => PhoneRules.ValidateNumber("   "));
        Assert.Throws<DomainException>(() => PhoneRules.ValidateNumber(null!));
    }

    [Fact]
    public void ValidateNumber_Should_Throw_When_Too_Short()
    {
        // Arrange
        var shortNumber = "1234567"; // 7 digits (min is 8)

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => PhoneRules.ValidateNumber(shortNumber));
        Assert.Contains("at least 8 digits", exception.Message);
    }

    [Fact]
    public void ValidateNumber_Should_Throw_When_Too_Long()
    {
        // Arrange
        var longNumber = new string('1', 21); // 21 chars (max is 20)

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => PhoneRules.ValidateNumber(longNumber));
        Assert.Contains("at most 20 characters", exception.Message);
    }

    [Fact]
    public void ValidateNumber_Should_Pass_When_Valid()
    {
        // Act (should not throw)
        PhoneRules.ValidateNumber("11999999999"); // 11 digits
        PhoneRules.ValidateNumber("(11) 99999-9999"); // With formatting
        PhoneRules.ValidateNumber("12345678"); // Min length (8 digits)
        PhoneRules.ValidateNumber(new string('1', 20)); // Max length
    }

    [Fact]
    public void ValidateNumber_Should_Accept_Formatted_Numbers()
    {
        // Act (should not throw)
        PhoneRules.ValidateNumber("(11) 99999-9999");
        PhoneRules.ValidateNumber("11 99999-9999");
        PhoneRules.ValidateNumber("+55 11 99999-9999");
    }
}
