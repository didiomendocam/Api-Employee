using Domain.Enums;
using Domain.Exceptions;
using Domain.Rules;

namespace Domain.Entities;

/// <summary>
/// Employee entity representing an employee in the domain
/// </summary>
public class Employee : Entity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }
    public Role Role { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public List<Phone> Phones { get; private set; } = new();

    protected Employee() : base() { }

    /// <summary>
    /// Factory method to create a new Employee
    /// </summary>
    public static Employee Create(
        string firstName,
        string lastName,
        string email,
        string document,
        DateTime birthDate,
        Role role,
        string passwordHash,
        IEnumerable<Phone>? phones = null)
    {
        EmployeeRules.ValidateFirstName(firstName);
        EmployeeRules.ValidateLastName(lastName);
        EmployeeRules.ValidateEmail(email);
        EmployeeRules.ValidateDocument(document);
        EmployeeRules.ValidateBirthDate(birthDate);
        EmployeeRules.ValidateRole(role);
        EmployeeRules.ValidatePasswordHash(passwordHash);

        var employee = new Employee
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Document = document,
            BirthDate = birthDate,
            Role = role,
            PasswordHash = passwordHash
        };

        if (phones != null)
        {
            EmployeeRules.ValidatePhones(phones);
            employee.Phones.AddRange(phones);
        }

        return employee;
    }

    /// <summary>
    /// Updates employee basic information
    /// </summary>
    public void Update(
        string firstName,
        string lastName,
        string email,
        string document,
        DateTime birthDate,
        Role role,
        IEnumerable<Phone>? phones = null)
    {
        EmployeeRules.ValidateFirstName(firstName);
        EmployeeRules.ValidateLastName(lastName);
        EmployeeRules.ValidateEmail(email);
        EmployeeRules.ValidateDocument(document);
        EmployeeRules.ValidateBirthDate(birthDate);
        EmployeeRules.ValidateRole(role);

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Document = document;
        BirthDate = birthDate;
        Role = role;

        if (phones != null)
        {
            EmployeeRules.ValidatePhones(phones);
            Phones.Clear();
            Phones.AddRange(phones);
        }

        MarkAsUpdated();
    }

    /// <summary>
    /// Updates employee password hash
    /// </summary>
    public void UpdatePasswordHash(string passwordHash)
    {
        EmployeeRules.ValidatePasswordHash(passwordHash);
        PasswordHash = passwordHash;
        MarkAsUpdated();
    }

    /// <summary>
    /// Replaces all phones for the employee
    /// </summary>
    public void ReplacePhones(IEnumerable<Phone> phones)
    {
        if (phones == null)
            throw new DomainException("A lista de telefones não pode ser nula.");

        EmployeeRules.ValidatePhones(phones);
        Phones.Clear();
        Phones.AddRange(phones);
        MarkAsUpdated();
    }

    /// <summary>
    /// Adds a phone to the employee (maximum 2 phones)
    /// </summary>
    public void AddPhone(Phone phone)
    {
        if (phone == null)
            throw new DomainException("O telefone não pode ser nulo.");

        if (Phones.Count >= 2)
            throw new DomainException("Um funcionário pode ter no máximo 2 telefones.");

        if (phone.EmployeeId != Id)
            throw new DomainException("O telefone deve pertencer a este funcionário.");

        PhoneRules.ValidateNumber(phone.Number);
        Phones.Add(phone);
        MarkAsUpdated();
    }

    /// <summary>
    /// Removes a phone from the employee
    /// </summary>
    public void RemovePhone(Guid phoneId)
    {
        var phone = Phones.FirstOrDefault(p => p.Id == phoneId);
        if (phone == null)
            throw new DomainException("Telefone não encontrado.");

        Phones.Remove(phone);
        MarkAsUpdated();
    }
}
