using Application.Employees.Create;
using Application.Employees.Delete;
using Application.Employees.GetAll;
using Application.Employees.GetById;
using Application.Employees.Responses;
using Application.Employees.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Employees management controller
/// </summary>
[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new employee
    /// </summary>
    /// <param name="request">Employee data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created employee ID</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand();
        var employeeId = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employeeId },
            new { id = employeeId }
        );
    }

    /// <summary>
    /// Returns all employees
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of employees</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var employees = await _mediator.Send(
            new GetAllEmployeesQuery(),
            cancellationToken
        );

        return Ok(employees);
    }

    /// <summary>
    /// Returns an employee by ID
    /// </summary>
    /// <param name="id">Employee ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Employee data</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _mediator.Send(
            new GetByIdEmployeeQuery(id),
            cancellationToken
        );

        if (employee is null)
            return NotFound(new { message = "Funcionário não encontrado." });

        return Ok(employee);
    }

    /// <summary>
    /// Updates an employee
    /// </summary>
    /// <param name="id">Employee ID</param>
    /// <param name="request">Updated employee data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content if successful</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand(id);
        var success = await _mediator.Send(command, cancellationToken);

        if (!success)
            return NotFound(new { message = "Funcionário não encontrado." });

        return NoContent();
    }

    /// <summary>
    /// Deletes an employee
    /// </summary>
    /// <param name="id">Employee ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content if successful</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var success = await _mediator.Send(
            new DeleteEmployeeCommand(id),
            cancellationToken
        );

        if (!success)
            return NotFound(new { message = "Funcionário não encontrado." });

        return NoContent();
    }
}
