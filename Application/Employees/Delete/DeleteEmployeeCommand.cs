using MediatR;

namespace Application.Employees.Delete;

/// <summary>
/// Command to delete an employee
/// </summary>
public record DeleteEmployeeCommand(Guid Id) : IRequest<bool>;
