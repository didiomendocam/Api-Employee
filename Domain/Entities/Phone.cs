using Domain.Exceptions;
using Domain.Rules;

namespace Domain.Entities;

/// <summary>
/// Phone entity representing an employee's phone
/// </summary>
public class Phone : Entity
{
    public string Number { get; private set; } = string.Empty;
    public Guid EmployeeId { get; private set; }

    protected Phone() : base() { }

    /// <summary>
    /// Factory method to create a new Phone
    /// </summary>
    public static Phone Create(string number, Guid employeeId)
    {
        if (employeeId == Guid.Empty)
            throw new DomainException("O ID do funcionário é obrigatório.");

        PhoneRules.ValidateNumber(number);

        return new Phone
        {
            Number = number,
            EmployeeId = employeeId
        };
    }

    /// <summary>
    /// Updates the phone number
    /// </summary>
    public void UpdateNumber(string number)
    {
        PhoneRules.ValidateNumber(number);
        Number = number;
        MarkAsUpdated();
    }
}
