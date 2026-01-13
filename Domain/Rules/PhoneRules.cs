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
            throw new DomainException("O número de telefone é obrigatório.");

        // Remove caracteres não numéricos para validação
        var cleanNumber = new string(number.Where(char.IsDigit).ToArray());

        if (cleanNumber.Length < MinNumberLength)
            throw new DomainException($"O número de telefone deve ter no mínimo {MinNumberLength} dígitos.");

        if (number.Length > MaxNumberLength)
            throw new DomainException($"O número de telefone deve ter no máximo {MaxNumberLength} caracteres.");
    }
}
