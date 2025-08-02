using Conspectre.Abstractions;
using Conspectre.Pages;
using Example.Models;
using Example.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Example.Pages;

public class UserListPage : BasePage
{
    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;
    private readonly IUserService _userService;
    private readonly IAuthenticationService _authService;
    
    private List<User> _users = new();
    private int _selectedIndex = 0;
    
    public override string Title => "User Management";

    public UserListPage(INavigationContext navigationContext, IToastContext toastContext, IUserService userService, IAuthenticationService authService)
    {
        _navigationContext = navigationContext;
        _toastContext = toastContext;
        _userService = userService;
        _authService = authService;
    }

    public override async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        _users = await _userService.GetUsersAsync();
        await base.InitializeAsync(cancellationToken);
    }

    public override ValueTask<IRenderable> RenderHeaderAsync()
    {
        var headerText = $"[green]Welcome, {_authService.CurrentUser}![/] | [blue]Users: {_users.Count}[/]";
        return ValueTask.FromResult<IRenderable>(new Markup(headerText));
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var table = new Table()
            .AddColumn("[yellow]ID[/]")
            .AddColumn("[yellow]Username[/]")
            .AddColumn("[yellow]Full Name[/]")
            .AddColumn("[yellow]Email[/]")
            .AddColumn("[yellow]Role[/]")
            .AddColumn("[yellow]Status[/]")
            .AddColumn("[yellow]Last Login[/]");

        for (int i = 0; i < _users.Count; i++)
        {
            var user = _users[i];
            var isSelected = i == _selectedIndex;
            var prefix = isSelected ? "[green]► " : "  ";
            var suffix = isSelected ? "[/]" : "";
            
            var statusColor = user.IsActive ? "green" : "red";
            var statusText = user.IsActive ? "Active" : "Inactive";
            
            table.AddRow(
                $"{prefix}{user.Id}{suffix}",
                $"{prefix}{user.Username}{suffix}",
                $"{prefix}{user.FullName}{suffix}",
                $"{prefix}{user.Email}{suffix}",
                $"{prefix}{user.Role}{suffix}",
                $"{prefix}[{statusColor}]{statusText}[/]{suffix}",
                $"{prefix}{user.LastLoginAt:MMM dd, yyyy}{suffix}"
            );
        }

        var panel = new Panel(table)
            .Header("User List")
            .BorderColor(Color.Blue);

        return ValueTask.FromResult<IRenderable>(panel);
    }

    public override ValueTask<IRenderable> RenderFooterAsync()
    {
        var footer = new Markup("""
            [yellow]↑↓[/] Navigate | [yellow]ENTER[/] View Details | [yellow]L[/] Logout | [yellow]ESC[/] Back
            """);
        return ValueTask.FromResult<IRenderable>(footer);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.UpArrow:
                if (_selectedIndex > 0)
                {
                    _selectedIndex--;
                }
                return true;

            case ConsoleKey.DownArrow:
                if (_selectedIndex < _users.Count - 1)
                {
                    _selectedIndex++;
                }
                return true;

            case ConsoleKey.Enter:
                if (_users.Count > 0)
                {
                    var selectedUser = _users[_selectedIndex];
                    await _navigationContext.NavigateToAsync<UserDetailPage>(selectedUser.Id);
                }
                return true;

            case ConsoleKey.L:
                await _authService.LogoutAsync();
                await _toastContext.ShowInfoAsync("Logged out successfully");
                await _navigationContext.NavigateToAsync<LoginPage>();
                return true;
        }

        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }
}