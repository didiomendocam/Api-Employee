using Domain.Interfaces;
using MediatR;

namespace Application.Employees.Delete;

/// <summary>
/// Handler for DeleteEmployeeCommand
/// </summary>
public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (employee is null)
            throw new Domain.Exceptions.DomainException("Funcionário não encontrado.");

        await _repository.DeleteAsync(request.Id, cancellationToken);

        return true;
    }
}
