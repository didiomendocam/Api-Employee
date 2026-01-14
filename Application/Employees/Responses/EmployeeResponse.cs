using Domain.Enums;

namespace Application.Employees.Responses;

/// <summary>
/// Response DTO for Employee
/// </summary>
public record EmployeeResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Document,
    DateTime BirthDate,
    Role Role,
    List<string> Phones,
    DateTime CreatedAt,
    DateTime? UpdatedAt
)
{
    /// <summary>
    /// Full name of the employee
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}
