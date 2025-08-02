namespace Example.Services;

public class AuthenticationService : IAuthenticationService
{
    public bool IsAuthenticated { get; private set; }
    public string? CurrentUser { get; private set; }

    public Task<bool> LoginAsync(string username, string password)
    {
        if (username == "admin" && password == "admin")
        {
            IsAuthenticated = true;
            CurrentUser = username;
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task LogoutAsync()
    {
        IsAuthenticated = false;
        CurrentUser = null;
        return Task.CompletedTask;
    }
}