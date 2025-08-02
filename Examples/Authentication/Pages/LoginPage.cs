namespace Authentication.Pages;

using Conspectre.Abstractions;
using Conspectre.Pages;
using Services;
using Spectre.Console;
using Spectre.Console.Rendering;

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
        this._navigationContext = navigationContext;
        this._toastContext = toastContext;
        this._authService = authService;
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var usernameIndicator = this._isUsernameField ? "[bold green]> [/]" : "  ";
        var passwordIndicator = !this._isUsernameField ? "[bold green]> [/]" : "  ";
        var usernameCursor = this._isUsernameField ? "[blink bold green]|[/]" : "";
        var passwordCursor = !this._isUsernameField ? "[blink bold green]|[/]" : "";

        var content = new Markup($"""
                                  {usernameIndicator}[yellow]Username:[/] [{(this._isUsernameField ? "bold green" : "dim")}]{this._username}[/]{usernameCursor}
                                  {passwordIndicator}[yellow]Password:[/] [{(!this._isUsernameField ? "bold green" : "dim")}]{new string('*', this._password.Length)}[/]{passwordCursor}

                                  [blue]Navigation:[/]
                                  [yellow]TAB[/] - Switch fields
                                  [yellow]ENTER[/] - Login
                                  [yellow]ESC[/] - Exit application

                                  [dim]Use admin/admin to login[/]
                                  """);

        var loginForm = new Panel(content)
                        .Header("Login to Admin Panel")
                        .BorderColor(this._isUsernameField ? Color.Green : Color.Blue)
                        .Expand();

        return ValueTask.FromResult<IRenderable>(loginForm);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.Tab:
                this._isUsernameField = !this._isUsernameField;
                return true;

            case ConsoleKey.Enter:
                var loginSuccess = await this._authService.LoginAsync(this._username, this._password);

                if (loginSuccess)
                {
                    await this._toastContext.ShowSuccessAsync("Login successful!");

                    this._username = string.Empty;
                    this._password = string.Empty;
                    this._isUsernameField = true;

                    await this._navigationContext.NavigateToAsync<UserListPage>();
                }
                else
                {
                    await this._toastContext.ShowErrorAsync("Invalid credentials. Use admin/admin");
                    this._username = string.Empty;
                    this._password = string.Empty;
                    this._isUsernameField = true;
                }

                return true;

            case ConsoleKey.Backspace:
                if (this._isUsernameField && this._username.Length > 0)
                {
                    this._username = this._username[..^1];
                }
                else if (!this._isUsernameField && this._password.Length > 0)
                {
                    this._password = this._password[..^1];
                }

                return true;

            case ConsoleKey.Escape:
                await this._navigationContext.ExitAsync();
                return true;

            default:
                if (!char.IsControl(keyInfo.KeyChar))
                {
                    if (this._isUsernameField)
                    {
                        this._username += keyInfo.KeyChar;
                    }
                    else
                    {
                        this._password += keyInfo.KeyChar;
                    }

                    return true;
                }

                break;
        }

        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }
}