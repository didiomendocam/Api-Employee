using Domain.Enums;

namespace Application.Employees.Update;

/// <summary>
/// Request DTO for updating an employee (API layer)
/// </summary>
public record UpdateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email,
    string Document,
    DateTime BirthDate,
    Role Role,
    List<string>? Phones = null
)
{
    /// <summary>
    /// Converts Request to Command for internal use
    /// </summary>
    public UpdateEmployeeCommand ToCommand(Guid id)
        => new UpdateEmployeeCommand(
            id,
            FirstName,
            LastName,
            Email,
            Document,
            BirthDate,
            Role,
            Phones
        );
}
