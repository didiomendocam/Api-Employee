using Domain.Enums;
using MediatR;

namespace Application.Employees.Update;

/// <summary>
/// Command to update an employee
/// </summary>
public record UpdateEmployeeCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Document,
    DateTime BirthDate,
    Role Role,
    List<string>? Phones = null
) : IRequest<bool>;
