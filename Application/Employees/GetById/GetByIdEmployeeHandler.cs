using Application.Employees.Responses;
using Domain.Interfaces;
using MediatR;

namespace Application.Employees.GetById;

/// <summary>
/// Handler for GetByIdEmployeeQuery
/// </summary>
public class GetByIdEmployeeHandler : IRequestHandler<GetByIdEmployeeQuery, EmployeeResponse?>
{
    private readonly IEmployeeRepository _repository;

    public GetByIdEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EmployeeResponse?> Handle(
        GetByIdEmployeeQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (employee is null)
            return null; // Return null for queries (not an error, just not found)

        return new EmployeeResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.Document,
            employee.BirthDate,
            employee.Role,
            employee.Phones.Select(p => p.Number).ToList(),
            employee.CreatedAt,
            employee.UpdatedAt
        );
    }
}
