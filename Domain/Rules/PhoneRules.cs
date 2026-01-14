using Domain.Exceptions;

namespace Domain.Rules;

/// <summary>
/// Business rules for the Phone entity
/// </summary>
public static class PhoneRules
{
    private const int MinNumberLength = 8;
    private const int MaxNumberLength = 20;

    public static void ValidateNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("Phone number is required.");

        // Remove non-numeric characters for validation
        var cleanNumber = new string(number.Where(char.IsDigit).ToArray());

        if (cleanNumber.Length < MinNumberLength)
            throw new DomainException($"Phone number must have at least {MinNumberLength} digits.");

        if (number.Length > MaxNumberLength)
            throw new DomainException($"Phone number must have at most {MaxNumberLength} characters.");
    }
}
