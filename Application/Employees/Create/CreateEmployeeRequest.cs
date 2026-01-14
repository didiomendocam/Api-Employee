using Domain.Enums;

namespace Application.Employees.Create;

/// <summary>
/// Request DTO for creating an employee (API layer)
/// </summary>
public record CreateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email,
    string Document,
    DateTime BirthDate,
    Role Role,
    string Password,
    List<string>? Phones = null
)
{
    /// <summary>
    /// Converts Request to Command for internal use
    /// </summary>
    public CreateEmployeeCommand ToCommand()
        => new CreateEmployeeCommand(
            FirstName,
            LastName,
            Email,
            Document,
            BirthDate,
            Role,
            Password,
            Phones
        );
}
