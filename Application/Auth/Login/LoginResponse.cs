namespace Application.Auth.Login;

/// <summary>
/// Response for login operation
/// </summary>
public record LoginResponse(
    string AccessToken,
    int ExpiresIn
);
