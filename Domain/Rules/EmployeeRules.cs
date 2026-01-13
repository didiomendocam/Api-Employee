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
    private const int MinPasswordHashLength = 32; // Hash mínimo (ex: MD5 tem 32 chars)

    public static void ValidateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("O primeiro nome é obrigatório.");

        if (firstName.Length < MinFirstNameLength)
            throw new DomainException($"O primeiro nome deve ter no mínimo {MinFirstNameLength} caracteres.");

        if (firstName.Length > MaxFirstNameLength)
            throw new DomainException($"O primeiro nome deve ter no máximo {MaxFirstNameLength} caracteres.");
    }

    public static void ValidateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("O sobrenome é obrigatório.");

        if (lastName.Length < MinLastNameLength)
            throw new DomainException($"O sobrenome deve ter no mínimo {MinLastNameLength} caracteres.");

        if (lastName.Length > MaxLastNameLength)
            throw new DomainException($"O sobrenome deve ter no máximo {MaxLastNameLength} caracteres.");
    }

    public static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("O e-mail do funcionário é obrigatório.");

        if (!IsValidEmail(email))
            throw new DomainException("O e-mail fornecido não é válido.");
    }

    public static void ValidateDocument(string document)
    {
        if (string.IsNullOrWhiteSpace(document))
            throw new DomainException("O documento é obrigatório.");

        // Remove caracteres não numéricos para validação
        var cleanDocument = new string(document.Where(char.IsDigit).ToArray());

        // Validação básica: CPF tem 11 dígitos, CNPJ tem 14
        if (cleanDocument.Length != 11 && cleanDocument.Length != 14)
            throw new DomainException("O documento deve ter 11 dígitos (CPF) ou 14 dígitos (CNPJ).");
    }

    public static void ValidateBirthDate(DateTime birthDate)
    {
        if (birthDate > DateTime.UtcNow)
            throw new DomainException("A data de nascimento não pode ser no futuro.");

        var age = CalculateAge(birthDate);
        if (age < MinAge)
            throw new DomainException($"O funcionário deve ter no mínimo {MinAge} anos de idade.");

        var maxDate = new DateTime(1900, 1, 1);
        if (birthDate < maxDate)
            throw new DomainException("A data de nascimento não pode ser anterior a 1900.");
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
            throw new DomainException($"O funcionário deve ter no mínimo {MinAge} anos de idade.");
    }

    public static void ValidateRole(Role role)
    {
        if (!Enum.IsDefined(typeof(Role), role))
            throw new DomainException("O papel/função fornecido não é válido.");
    }

    public static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("O hash da senha é obrigatório.");

        if (passwordHash.Length < MinPasswordHashLength)
            throw new DomainException($"O hash da senha deve ter no mínimo {MinPasswordHashLength} caracteres.");
    }

    public static void ValidatePhones(IEnumerable<Phone> phones)
    {
        if (phones == null)
            return;

        var phoneList = phones.ToList();

        if (phoneList.Count > MaxPhones)
            throw new DomainException($"Um funcionário pode ter no máximo {MaxPhones} telefones.");

        foreach (var phone in phoneList)
        {
            PhoneRules.ValidateNumber(phone.Number);
        }
    }

    public static void ValidateRoleHierarchy(Role currentUserRole, Role newEmployeeRole)
    {
        // Um usuário só pode criar funcionários com papel igual ou inferior ao seu
        if (newEmployeeRole > currentUserRole)
            throw new DomainException($"Você não tem permissão para criar um funcionário com o papel {newEmployeeRole}.");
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

        // Ajusta se o aniversário ainda não ocorreu este ano
        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }
}
