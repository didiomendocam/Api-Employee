using Application.Employees.Responses;
using Domain.Enums;
using Domain.Interfaces;
using MediatR;
using System.Diagnostics;

namespace Application.Employees.GetAll;

/// <summary>
/// Handler for GetAllEmployeesQuery
/// </summary>
public class GetAllEmployeesHandler : IRequestHandler<GetAllEmployeesQuery, List<EmployeeResponse>>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMetricsService _metrics;

    public GetAllEmployeesHandler(IEmployeeRepository repository, IMetricsService metrics)
    {
        _repository = repository;
        _metrics = metrics;
    }

    public async Task<List<EmployeeResponse>> Handle(
        GetAllEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var employees = await _repository.GetAllAsync(cancellationToken);

            // Update role distribution metrics
            var roleCounts = employees
                .GroupBy(e => e.Role)
                .ToDictionary(g => g.Key.ToString(), g => (double)g.Count());

            foreach (var role in Enum.GetValues<Role>())
            {
                var roleName = role.ToString();
                _metrics.SetEmployeesByRole(roleName, roleCounts.GetValueOrDefault(roleName, 0));
            }

            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("get_all", "success", stopwatch.Elapsed.TotalSeconds);

            return employees.Select(e => new EmployeeResponse(
                e.Id,
                e.FirstName,
                e.LastName,
                e.Email,
                e.Document,
                e.BirthDate,
                e.Role,
                e.Phones.Select(p => p.Number).ToList(),
                e.CreatedAt,
                e.UpdatedAt
            )).ToList();
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("get_all", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
