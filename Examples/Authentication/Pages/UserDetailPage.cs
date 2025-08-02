using Conspectre.Abstractions;
using Conspectre.Pages;
using Example.Models;
using Example.Services;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Example.Pages;

public class UserDetailPage : BasePage
{
    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;
    private readonly IUserService _userService;
    private readonly int _userId;
    
    private User? _user;
    
    public override string Title => this._user?.FullName ?? "User Details";

    public UserDetailPage(INavigationContext navigationContext, IToastContext toastContext, IUserService userService, int userId)
    {
        this._navigationContext = navigationContext;
        this._toastContext = toastContext;
        this._userService = userService;
        this._userId = userId;
    }

    public override async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        this._user = await this._userService.GetUserByIdAsync(this._userId);
        
        if (this._user == null)
        {
            await this._toastContext.ShowErrorAsync($"User with ID {this._userId} not found");
            await this._navigationContext.NavigateBackAsync();
        }
        
        await base.InitializeAsync(cancellationToken);
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        if (this._user == null)
        {
            return ValueTask.FromResult<IRenderable>(new Markup("[red]User not found[/]"));
        }

        var statusColor = this._user.IsActive ? "green" : "red";
        var statusText = this._user.IsActive ? "Active" : "Inactive";
        
        var userInfo = new Grid()
            .AddColumn(new GridColumn().Width(20))
            .AddColumn(new GridColumn())
            .AddRow("[yellow]User ID:[/]", this._user.Id.ToString())
            .AddRow("[yellow]Username:[/]", this._user.Username)
            .AddRow("[yellow]Full Name:[/]", this._user.FullName)
            .AddRow("[yellow]Email:[/]", this._user.Email)
            .AddRow("[yellow]Role:[/]", this._user.Role)
            .AddRow("[yellow]Status:[/]", $"[{statusColor}]{statusText}[/]")
            .AddRow("[yellow]Created At:[/]", this._user.CreatedAt.ToString("MMM dd, yyyy 'at' HH:mm"))
            .AddRow("[yellow]Last Login:[/]", this._user.LastLoginAt.ToString("MMM dd, yyyy 'at' HH:mm"));

        var accountInfo = new Panel(userInfo)
            .Header($"User Details - {this._user.FullName}")
            .BorderColor(this._user.IsActive ? Color.Green : Color.Red)
            .Expand();

        var activityPanel = new Panel(new Markup($"""
            [blue]Account Activity:[/]
            • Created {GetTimeAgo(this._user.CreatedAt)}
            • Last login {GetTimeAgo(this._user.LastLoginAt)}
            • Account status: [{statusColor}]{statusText}[/]
            
            [blue]Quick Actions:[/]
            • View user activity logs
            • Reset user password
            • {(this._user.IsActive ? "Deactivate" : "Activate")} account
            • Send notification email
            """))
            .Header("Activity & Actions")
            .BorderColor(Color.Blue)
            .Expand();

        var layout = new Grid()
            .AddColumn(new GridColumn())
            .AddRow(accountInfo)
            .AddRow(Text.Empty)
            .AddRow(activityPanel);

        return ValueTask.FromResult<IRenderable>(layout);
    }

    public override ValueTask<IRenderable> RenderFooterAsync()
    {
        var footer = new Markup("""
            [yellow]E[/] Edit User | [yellow]T[/] Toggle Status | [yellow]R[/] Reset Password | [yellow]ESC[/] Back to List
            """);
        return ValueTask.FromResult<IRenderable>(footer);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        if (this._user == null) return await base.HandleInputAsync(keyInfo, cancellationToken);

        switch (keyInfo.Key)
        {
            case ConsoleKey.E:
                await this._toastContext.ShowInfoAsync("Edit functionality would be implemented here");
                return true;

            case ConsoleKey.T:
                this._user.IsActive = !this._user.IsActive;
                var statusText = this._user.IsActive ? "activated" : "deactivated";
                await this._toastContext.ShowSuccessAsync($"User {statusText} successfully");
                return true;

            case ConsoleKey.R:
                await this._toastContext.ShowSuccessAsync("Password reset email sent to user");
                return true;
        }

        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }

    private static string GetTimeAgo(DateTime dateTime)
    {
        var timeSpan = DateTime.Now - dateTime;
        
        return timeSpan.TotalDays switch
        {
            >= 365 => $"{(int)(timeSpan.TotalDays / 365)} year(s) ago",
            >= 30 => $"{(int)(timeSpan.TotalDays / 30)} month(s) ago",
            >= 1 => $"{(int)timeSpan.TotalDays} day(s) ago",
            _ => timeSpan.TotalHours >= 1 ? $"{(int)timeSpan.TotalHours} hour(s) ago" : "Less than an hour ago"
        };
    }
}