using Domain.Entities;
using Domain.Interfaces;
using Domain.Rules;
using MediatR;
using System.Diagnostics;

namespace Application.Employees.Create;

/// <summary>
/// Handler for CreateEmployeeCommand
/// </summary>
public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUser _currentUser;
    private readonly IMetricsService _metrics;

    public CreateEmployeeHandler(
        IEmployeeRepository repository,
        IPasswordHasher passwordHasher,
        ICurrentUser currentUser,
        IMetricsService metrics)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
        _metrics = metrics;
    }

    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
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

            // Check if email already exists
            var existingEmployee = await _repository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingEmployee != null)
            {
                _metrics.RecordEmployeeOperation("create", "failed_email_exists", 0);
                throw new Domain.Exceptions.DomainException("Já existe um funcionário cadastrado com este e-mail.");
            }

            // Hash password
            var passwordHash = _passwordHasher.Hash(request.Password);

            // Create employee entity (without phones first)
            var employee = Employee.Create(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Document,
                request.BirthDate,
                request.Role,
                passwordHash,
                null // Phones will be added after employee is created
            );

            // Add employee to repository first to get the ID
            await _repository.AddAsync(employee, cancellationToken);

            // Create and add phones if provided
            if (request.Phones != null && request.Phones.Any())
            {
                foreach (var phoneNumber in request.Phones)
                {
                    var phone = Phone.Create(phoneNumber, employee.Id);
                    employee.AddPhone(phone);
                }
                await _repository.UpdateAsync(employee, cancellationToken);
            }

            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("create", "success", stopwatch.Elapsed.TotalSeconds);

            return employee.Id;
        }
        catch (Exception)
        {
            stopwatch.Stop();
            _metrics.RecordEmployeeOperation("create", "failed", stopwatch.Elapsed.TotalSeconds);
            throw;
        }
    }
}
