using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Rules;

/// <summary>
/// Business rules for the Employee entity
/// </summary>
public static class EmployeeRules
{
    private const int MinFirstNameLength = 2;
    private const int MaxFirstNameLength = 50;
    private const int MinLastNameLength = 2;
    private const int MaxLastNameLength = 50;
    private const int MinAge = 18;
    private const int MaxPhones = 2;
    private const int MinPasswordHashLength = 32; // Minimum hash length (e.g., MD5 has 32 chars)

    public static void ValidateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("First name is required.");

        if (firstName.Length < MinFirstNameLength)
            throw new DomainException($"First name must have at least {MinFirstNameLength} characters.");

        if (firstName.Length > MaxFirstNameLength)
            throw new DomainException($"First name must have at most {MaxFirstNameLength} characters.");
    }

    public static void ValidateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Last name is required.");

        if (lastName.Length < MinLastNameLength)
            throw new DomainException($"Last name must have at least {MinLastNameLength} characters.");

        if (lastName.Length > MaxLastNameLength)
            throw new DomainException($"Last name must have at most {MaxLastNameLength} characters.");
    }

    public static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Employee email is required.");

        if (!IsValidEmail(email))
            throw new DomainException("The provided email is not valid.");
    }

    public static void ValidateDocument(string document)
    {
        if (string.IsNullOrWhiteSpace(document))
            throw new DomainException("Document is required.");

        // Remove non-numeric characters for validation
        var cleanDocument = new string(document.Where(char.IsDigit).ToArray());

        // Basic validation: CPF has 11 digits, CNPJ has 14
        if (cleanDocument.Length != 11 && cleanDocument.Length != 14)
            throw new DomainException("Document must have 11 digits (CPF) or 14 digits (CNPJ).");
    }

    public static void ValidateBirthDate(DateTime birthDate)
    {
        if (birthDate > DateTime.UtcNow)
            throw new DomainException("Birth date cannot be in the future.");

        var age = CalculateAge(birthDate);
        if (age < MinAge)
            throw new DomainException($"Employee must be at least {MinAge} years old.");

        var maxDate = new DateTime(1900, 1, 1);
        if (birthDate < maxDate)
            throw new DomainException("Birth date cannot be before 1900.");
    }

    /// <summary>
    /// Validates employee age (must be at least 18 years old)
    /// </summary>
    public static void ValidateAge(DateTime birthDate)
    {
        var age = DateTime.Today.Year - birthDate.Year;
        if (birthDate > DateTime.Today.AddYears(-age)) 
            age--;

        if (age < MinAge)
            throw new DomainException($"Employee must be at least {MinAge} years old.");
    }

    public static void ValidateRole(Role role)
    {
        if (!Enum.IsDefined(typeof(Role), role))
            throw new DomainException("The provided role is not valid.");
    }

    public static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        if (passwordHash.Length < MinPasswordHashLength)
            throw new DomainException($"Password hash must have at least {MinPasswordHashLength} characters.");
    }

    public static void ValidatePhones(IEnumerable<Phone> phones)
    {
        if (phones == null)
            return;

        var phoneList = phones.ToList();

        if (phoneList.Count > MaxPhones)
            throw new DomainException($"An employee can have at most {MaxPhones} phones.");

        foreach (var phone in phoneList)
        {
            PhoneRules.ValidateNumber(phone.Number);
        }
    }

    public static void ValidateRoleHierarchy(Role currentUserRole, Role newEmployeeRole)
    {
        // A user can only create employees with a role equal to or lower than their own
        if (newEmployeeRole > currentUserRole)
            throw new DomainException($"You do not have permission to create an employee with the role {newEmployeeRole}.");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.UtcNow;
        var age = today.Year - birthDate.Year;

        // Adjust if birthday has not occurred this year yet
        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }
}
