using Domain.Interfaces;
using MediatR;

namespace Application.Auth.Login;

/// <summary>
/// Handler for LoginCommand
/// </summary>
public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IEmployeeRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IMetricsService _metrics;

    public LoginHandler(
        IEmployeeRepository repository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IMetricsService metrics)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _metrics = metrics;
    }

    public async Task<LoginResponse?> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByEmailAsync(
            request.Email,
            cancellationToken
        );

        if (employee is null)
            return null;

        if (!_passwordHasher.Verify(request.Password, employee.PasswordHash))
            return null;

        var token = _tokenService.Generate(employee);

        return new LoginResponse(
            AccessToken: token,
            ExpiresIn: 3600 // 1 hour in seconds
        );
    }
}
