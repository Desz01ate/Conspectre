namespace Authentication.Pages;

using Conspectre.Abstractions;
using Conspectre.Pages;
using Models;
using Services;
using Spectre.Console;
using Spectre.Console.Rendering;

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
        this._navigationContext = navigationContext;
        this._toastContext = toastContext;
        this._userService = userService;
        this._authService = authService;
    }

    public override async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        this._users = await this._userService.GetUsersAsync();
        await base.InitializeAsync(cancellationToken);
    }

    public override ValueTask<IRenderable> RenderHeaderAsync()
    {
        var headerText = $"[green]Welcome, {this._authService.CurrentUser}![/] | [blue]Users: {this._users.Count}[/]";
        return ValueTask.FromResult<IRenderable>(new Markup(headerText));
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var table = new Table()
                    .AddColumn(new TableColumn("[yellow]ID[/]").Width(6))
                    .AddColumn(new TableColumn("[yellow]Username[/]").Width(15))
                    .AddColumn(new TableColumn("[yellow]Full Name[/]"))
                    .AddColumn(new TableColumn("[yellow]Email[/]"))
                    .AddColumn(new TableColumn("[yellow]Role[/]").Width(12))
                    .AddColumn(new TableColumn("[yellow]Status[/]").Width(10))
                    .AddColumn(new TableColumn("[yellow]Last Login[/]").Width(12))
                    .Expand();

        for (int i = 0; i < this._users.Count; i++)
        {
            var user = this._users[i];
            var isSelected = i == this._selectedIndex;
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
                    .BorderColor(Color.Blue)
                    .Expand();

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
                if (this._selectedIndex > 0)
                {
                    this._selectedIndex--;
                }

                return true;

            case ConsoleKey.DownArrow:
                if (this._selectedIndex < this._users.Count - 1)
                {
                    this._selectedIndex++;
                }

                return true;

            case ConsoleKey.Enter:
                if (this._users.Count > 0)
                {
                    var selectedUser = this._users[this._selectedIndex];
                    await this._navigationContext.NavigateToAsync<UserDetailPage>(selectedUser.Id);
                }

                return true;

            case ConsoleKey.B:
            case ConsoleKey.L:
                await this._authService.LogoutAsync();
                await this._toastContext.ShowInfoAsync("Logged out successfully");

                await this._navigationContext.NavigateBackAsync();
                return true;
        }

        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }
}