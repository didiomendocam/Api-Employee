using FluentValidation;

namespace Application.Employees.Update;

/// <summary>
/// Validator for UpdateEmployeeCommand using FluentValidation
/// </summary>
public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O ID do funcionário é obrigatório.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("O primeiro nome é obrigatório.")
            .MinimumLength(2).WithMessage("O primeiro nome deve ter no mínimo 2 caracteres.")
            .MaximumLength(50).WithMessage("O primeiro nome deve ter no máximo 50 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("O sobrenome é obrigatório.")
            .MinimumLength(2).WithMessage("O sobrenome deve ter no mínimo 2 caracteres.")
            .MaximumLength(50).WithMessage("O sobrenome deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail fornecido não é válido.")
            .MaximumLength(255).WithMessage("O e-mail deve ter no máximo 255 caracteres.");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("O documento é obrigatório.")
            .Must(BeValidDocument).WithMessage("O documento deve ter 11 dígitos (CPF) ou 14 dígitos (CNPJ).");

        RuleFor(x => x.BirthDate)
            .NotEmpty().WithMessage("A data de nascimento é obrigatória.")
            .LessThan(DateTime.UtcNow).WithMessage("A data de nascimento não pode ser no futuro.")
            .Must(BeValidAge).WithMessage("O funcionário deve ter no mínimo 18 anos de idade.");

        RuleFor(x => x.Phones)
            .Must(phones => phones == null || phones.Count <= 2)
            .WithMessage("Um funcionário pode ter no máximo 2 telefones.");

        When(x => x.Phones != null, () =>
        {
            RuleForEach(x => x.Phones)
                .NotEmpty().WithMessage("O número do telefone não pode ser vazio.")
                .MaximumLength(20).WithMessage("O número do telefone deve ter no máximo 20 caracteres.");
        });
    }

    private static bool BeValidDocument(string document)
    {
        if (string.IsNullOrWhiteSpace(document))
            return false;

        var cleanDocument = new string(document.Where(char.IsDigit).ToArray());
        return cleanDocument.Length == 11 || cleanDocument.Length == 14;
    }

    private static bool BeValidAge(DateTime birthDate)
    {
        var today = DateTime.UtcNow;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age >= 18;
    }
}
