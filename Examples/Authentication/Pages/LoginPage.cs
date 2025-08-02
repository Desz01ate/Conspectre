using Conspectre.Abstractions;
using Conspectre.Pages;
using Example.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Example.Pages;

public class LoginPage : BasePage
{
    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;
    private readonly IAuthenticationService _authService;
    
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isUsernameField = true;
    
    public override string Title => "Admin Login";

    public LoginPage(INavigationContext navigationContext, IToastContext toastContext, IAuthenticationService authService)
    {
        _navigationContext = navigationContext;
        _toastContext = toastContext;
        _authService = authService;
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var loginForm = new Panel(new Markup($"""
            [yellow]Username:[/] {(_isUsernameField ? "[green]" : "[dim]")}{_username}{(_isUsernameField ? "[/]" : "[/]")}
            [yellow]Password:[/] {(!_isUsernameField ? "[green]" : "[dim]")}{new string('*', _password.Length)}{(!_isUsernameField ? "[/]" : "[/]")}
            
            [blue]Navigation:[/]
            [yellow]TAB[/] - Switch fields
            [yellow]ENTER[/] - Login
            [yellow]ESC[/] - Exit application
            
            [dim]Use admin/admin to login[/]
            """))
            .Header("Login to Admin Panel")
            .BorderColor(_isUsernameField ? Color.Green : Color.Blue);

        return ValueTask.FromResult<IRenderable>(loginForm);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.Tab:
                _isUsernameField = !_isUsernameField;
                return true;

            case ConsoleKey.Enter:
                var loginSuccess = await _authService.LoginAsync(_username, _password);
                if (loginSuccess)
                {
                    await _toastContext.ShowSuccessAsync("Login successful!");
                    await _navigationContext.NavigateToAsync<UserListPage>();
                }
                else
                {
                    await _toastContext.ShowErrorAsync("Invalid credentials. Use admin/admin");
                    _username = string.Empty;
                    _password = string.Empty;
                    _isUsernameField = true;
                }
                return true;

            case ConsoleKey.Backspace:
                if (_isUsernameField && _username.Length > 0)
                {
                    _username = _username[..^1];
                }
                else if (!_isUsernameField && _password.Length > 0)
                {
                    _password = _password[..^1];
                }
                return true;

            case ConsoleKey.Escape:
                await _navigationContext.ExitAsync();
                return true;

            default:
                if (!char.IsControl(keyInfo.KeyChar))
                {
                    if (_isUsernameField)
                    {
                        _username += keyInfo.KeyChar;
                    }
                    else
                    {
                        _password += keyInfo.KeyChar;
                    }
                    return true;
                }
                break;
        }

        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }
}