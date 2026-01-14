using Application.Employees.Responses;
using Domain.Interfaces;
using MediatR;
using System.Diagnostics;

namespace Application.Employees.GetById;

/// <summary>
/// Handler for GetByIdEmployeeQuery
/// </summary>
public class GetByIdEmployeeHandler : IRequestHandler<GetByIdEmployeeQuery, EmployeeResponse?>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMetricsService _metrics;

    public GetByIdEmployeeHandler(IEmployeeRepository repository, IMetricsService metrics)
    {
        _repository = repository;
        _metrics = metrics;
    }

    public async Task<EmployeeResponse?> Handle(
        GetByIdEmployeeQuery request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (employee is null)
            {
                stopwatch.Stop();
                _metrics.RecordEmployeeOperation("get_by_id", "not_found", stopwatch.Elapsed.TotalSeconds);
                return null; // Return null for queries (not an error, just not found)
            }

            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("get_by_id", "success", stopwatch.Elapsed.TotalSeconds);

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
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("get_by_id", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
