using Application.Employees.Responses;
using MediatR;

namespace Application.Employees.GetAll;

/// <summary>
/// Query to get all employees
/// </summary>
public record GetAllEmployeesQuery : IRequest<List<EmployeeResponse>>;
