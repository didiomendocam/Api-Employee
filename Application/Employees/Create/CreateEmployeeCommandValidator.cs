using FluentValidation;

namespace Application.Employees.Create;

/// <summary>
/// Validator for CreateEmployeeCommand using FluentValidation
/// </summary>
public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MinimumLength(2).WithMessage("First name must have at least 2 characters.")
            .MaximumLength(50).WithMessage("First name must have at most 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MinimumLength(2).WithMessage("Last name must have at least 2 characters.")
            .MaximumLength(50).WithMessage("Last name must have at most 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("The provided email is not valid.")
            .MaximumLength(255).WithMessage("Email must have at most 255 characters.");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("Document is required.")
            .Must(BeValidDocument).WithMessage("Document must have 11 digits (CPF) or 14 digits (CNPJ).");

        RuleFor(x => x.BirthDate)
            .NotEmpty().WithMessage("Birth date is required.")
            .LessThan(DateTime.UtcNow).WithMessage("Birth date cannot be in the future.")
            .Must(BeValidAge).WithMessage("Employee must be at least 18 years old.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must have at least 6 characters.");

        RuleFor(x => x.Phones)
            .Must(phones => phones == null || phones.Count <= 2)
            .WithMessage("An employee can have at most 2 phones.");

        When(x => x.Phones != null, () =>
        {
            RuleForEach(x => x.Phones)
                .NotEmpty().WithMessage("Phone number cannot be empty.")
                .MaximumLength(20).WithMessage("Phone number must have at most 20 characters.");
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
