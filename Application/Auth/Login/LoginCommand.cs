using Application.Auth.Login;
using MediatR;

namespace Application.Auth.Login;

/// <summary>
/// Command for user login
/// </summary>
public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResponse?>;
