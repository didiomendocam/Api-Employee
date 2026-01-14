namespace Application.Auth.Login;

/// <summary>
/// Request DTO for user login (API layer)
/// </summary>
public record LoginRequest(
    string Email,
    string Password
)
{
    /// <summary>
    /// Converts Request to Command for internal use
    /// </summary>
    public LoginCommand ToCommand()
        => new LoginCommand(Email, Password);
}
