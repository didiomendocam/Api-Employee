using Application.Employees.Delete;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Moq;

namespace Tests.Application.Employees.Delete;

/// <summary>
/// Tests for DeleteEmployeeHandler
/// </summary>
public class DeleteEmployeeHandlerTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IMetricsService> _metricsMock;
    private readonly DeleteEmployeeHandler _handler;

    public DeleteEmployeeHandlerTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _metricsMock = new Mock<IMetricsService>();
        _handler = new DeleteEmployeeHandler(_repositoryMock.Object, _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Delete_Employee_When_Exists()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var employee = CreateValidEmployee(employeeId);

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        _repositoryMock.Setup(x => x.DeleteAsync(employeeId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new DeleteEmployeeCommand(employeeId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(x => x.DeleteAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Employee_Not_Found()
    {
        // Arrange
        var employeeId = Guid.NewGuid();

        _repositoryMock.Setup(x => x.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var command = new DeleteEmployeeCommand(employeeId);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            _handler.Handle(command, CancellationToken.None)
        );

        Assert.Contains("não encontrado", exception.Message);
        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Employee CreateValidEmployee(Guid id)
    {
        var passwordHash = new string('A', 60);
        var employee = Employee.Create(
            firstName: "Test",
            lastName: "User",
            email: "test@example.com",
            document: "12345678901",
            birthDate: DateTime.UtcNow.AddYears(-25),
            role: Role.Employee,
            passwordHash: passwordHash
        );

        // Use reflection to set ID for testing
        var idProperty = typeof(Entity).GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        if (idProperty != null)
        {
            idProperty.SetValue(employee, id);
        }

        return employee;
    }
}
