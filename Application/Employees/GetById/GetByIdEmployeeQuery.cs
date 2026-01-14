using Application.Employees.Responses;
using MediatR;

namespace Application.Employees.GetById;

/// <summary>
/// Query to get an employee by ID
/// </summary>
public record GetByIdEmployeeQuery(Guid Id) : IRequest<EmployeeResponse?>;
