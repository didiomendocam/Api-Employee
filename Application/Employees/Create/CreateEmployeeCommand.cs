using Domain.Enums;
using MediatR;

namespace Application.Employees.Create;

/// <summary>
/// Command to create a new employee
/// </summary>
public record CreateEmployeeCommand(
    string FirstName,
    string LastName,
    string Email,
    string Document,
    DateTime BirthDate,
    Role Role,
    string Password,
    List<string>? Phones = null
) : IRequest<Guid>;
