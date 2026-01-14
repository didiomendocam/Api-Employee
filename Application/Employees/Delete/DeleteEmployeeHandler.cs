using Domain.Interfaces;
using MediatR;
using System.Diagnostics;

namespace Application.Employees.Delete;

/// <summary>
/// Handler for DeleteEmployeeCommand
/// </summary>
public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;
    private readonly IMetricsService _metrics;

    public DeleteEmployeeHandler(IEmployeeRepository repository, IMetricsService metrics)
    {
        _repository = repository;
        _metrics = metrics;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (employee is null)
            {
                _metrics.RecordEmployeeOperation("delete", "failed_not_found", 0);
                throw new Domain.Exceptions.DomainException("Funcionário não encontrado.");
            }

            await _repository.DeleteAsync(request.Id, cancellationToken);

            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("delete", "success", stopwatch.Elapsed.TotalSeconds);

            return true;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("delete", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
