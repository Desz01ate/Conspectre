namespace Authentication.Services;

public interface IAuthenticationService
{
    Task<bool> LoginAsync(string username, string password);

    Task LogoutAsync();

    bool IsAuthenticated { get; }

    string? CurrentUser { get; }
}