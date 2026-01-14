# Domain Layer

The **Domain** layer is the core of the application, containing the business logic, entities, value objects, business rules, and domain interfaces. This layer has no dependencies on other layers and follows the principles of Domain-Driven Design (DDD) and Hexagonal Architecture.

## 📁 Structure

```
Domain/
├── Entities/          # Domain entities (Employee, Phone, Entity base class)
├── ValueObjects/     # Value objects (Email)
├── Enums/            # Domain enumerations (Role)
├── Rules/            # Business rules (EmployeeRules, PhoneRules)
├── Interfaces/       # Domain contracts (repositories, services)
└── Exceptions/       # Domain exceptions (DomainException)
```

## 🎯 Responsibilities

### Entities
- **`Employee`**: Core entity representing an employee with business logic for creation, updates, and phone management
- **`Phone`**: Entity representing an employee's phone number
- **`Entity`**: Base class for all entities with common properties (Id, CreatedAt, UpdatedAt)

### Value Objects
- **`Email`**: Value object ensuring email validation and immutability

### Business Rules
- **`EmployeeRules`**: Contains validation rules for employees:
  - Age validation (minimum 18 years)
  - Email validation
  - Password hash validation
  - Phone count validation (max 2 phones)
  - Role hierarchy validation
- **`PhoneRules`**: Contains validation rules for phone numbers

### Interfaces
- **`IEmployeeRepository`**: Contract for employee data access
- **`IRepository<T>`**: Generic repository contract
- **`IPasswordHasher`**: Contract for password hashing
- **`ITokenService`**: Contract for JWT token generation
- **`ICurrentUser`**: Contract for current user context
- **`IMetricsService`**: Contract for application metrics

### Exceptions
- **`DomainException`**: Custom exception for domain rule violations

## 🔗 Dependencies

**None** - This layer has zero dependencies on other projects or external libraries. It only uses .NET standard libraries.

## 📦 NuGet Packages

None - Pure domain logic with no external dependencies.

## 🏗️ Architecture Principles

1. **No Infrastructure Dependencies**: The domain layer does not depend on any infrastructure concerns
2. **Rich Domain Model**: Entities contain business logic, not just data
3. **Value Objects**: Used for concepts that have no identity but are important (Email)
4. **Business Rules**: Centralized in dedicated rule classes
5. **Interfaces**: Define contracts that will be implemented by other layers

## 💡 Usage Example

```csharp
// Creating an employee with business rules
var employee = Employee.Create(
    firstName: "John",
    lastName: "Doe",
    email: "john.doe@example.com",
    document: "12345678901",
    birthDate: DateTime.UtcNow.AddYears(-25),
    role: Role.Employee,
    passwordHash: hashedPassword
);

// Adding a phone (validates business rules)
var phone = Phone.Create("1234567890", employee.Id);
employee.AddPhone(phone);
```

## ✅ Validation

All business rules are enforced at the domain level:
- Email format validation
- Age validation (minimum 18 years)
- Phone count limit (maximum 2 phones)
- Role hierarchy validation
- Password hash validation

## 🔒 Encapsulation

Entities use private setters and factory methods to ensure:
- Immutability where appropriate
- Business rule enforcement
- Consistent state

## 📝 Notes

- This layer is the foundation of the application
- All business logic should be here, not in other layers
- Changes to this layer may require updates to other layers
- This layer is highly testable due to no external dependencies
