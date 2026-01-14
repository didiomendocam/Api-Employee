using Domain.Entities;
using Domain.Interfaces;
using Domain.Rules;
using MediatR;
using System.Diagnostics;

namespace Application.Employees.Update;

/// <summary>
/// Handler for UpdateEmployeeCommand
/// </summary>
public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IMetricsService _metrics;

    public UpdateEmployeeHandler(
        IEmployeeRepository repository,
        ICurrentUser currentUser,
        IMetricsService metrics)
    {
        _repository = repository;
        _currentUser = currentUser;
        _metrics = metrics;
    }

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            // Validate role hierarchy if user is authenticated
            if (_currentUser.IsAuthenticated)
            {
                EmployeeRules.ValidateRoleHierarchy(
                    _currentUser.Role,
                    request.Role
                );
            }

            var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (employee is null)
            {
                _metrics.RecordEmployeeOperation("update", "failed_not_found", 0);
                throw new Domain.Exceptions.DomainException("Funcionário não encontrado.");
            }

            // Check if email is being changed and if it's already in use by another employee
            if (employee.Email != request.Email)
            {
                var existingEmployee = await _repository.GetByEmailAsync(request.Email, cancellationToken);
                if (existingEmployee != null && existingEmployee.Id != request.Id)
                {
                    _metrics.RecordEmployeeOperation("update", "failed_email_exists", stopwatch.Elapsed.TotalSeconds);
                    throw new Domain.Exceptions.DomainException("Já existe outro funcionário cadastrado com este e-mail.");
                }
            }

            // Create phone entities if provided
            List<Phone>? phoneEntities = null;
            if (request.Phones != null && request.Phones.Any())
            {
                phoneEntities = request.Phones
                    .Select(phoneNumber => Phone.Create(phoneNumber, employee.Id))
                    .ToList();
            }

            // Update employee
            employee.Update(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Document,
                request.BirthDate,
                request.Role,
                phoneEntities
            );

            await _repository.UpdateAsync(employee, cancellationToken);

            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("update", "success", stopwatch.Elapsed.TotalSeconds);

            return true;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("update", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
