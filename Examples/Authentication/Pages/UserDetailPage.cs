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
    
    public override string Title => _user?.FullName ?? "User Details";

    public UserDetailPage(INavigationContext navigationContext, IToastContext toastContext, IUserService userService, int userId)
    {
        _navigationContext = navigationContext;
        _toastContext = toastContext;
        _userService = userService;
        _userId = userId;
    }

    public override async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        _user = await _userService.GetUserByIdAsync(_userId);
        
        if (_user == null)
        {
            await _toastContext.ShowErrorAsync($"User with ID {_userId} not found");
            await _navigationContext.NavigateBackAsync();
        }
        
        await base.InitializeAsync(cancellationToken);
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        if (_user == null)
        {
            return ValueTask.FromResult<IRenderable>(new Markup("[red]User not found[/]"));
        }

        var statusColor = _user.IsActive ? "green" : "red";
        var statusText = _user.IsActive ? "Active" : "Inactive";
        
        var userInfo = new Grid()
            .AddColumn()
            .AddColumn()
            .AddRow("[yellow]User ID:[/]", _user.Id.ToString())
            .AddRow("[yellow]Username:[/]", _user.Username)
            .AddRow("[yellow]Full Name:[/]", _user.FullName)
            .AddRow("[yellow]Email:[/]", _user.Email)
            .AddRow("[yellow]Role:[/]", _user.Role)
            .AddRow("[yellow]Status:[/]", $"[{statusColor}]{statusText}[/]")
            .AddRow("[yellow]Created At:[/]", _user.CreatedAt.ToString("MMM dd, yyyy 'at' HH:mm"))
            .AddRow("[yellow]Last Login:[/]", _user.LastLoginAt.ToString("MMM dd, yyyy 'at' HH:mm"));

        var accountInfo = new Panel(userInfo)
            .Header($"User Details - {_user.FullName}")
            .BorderColor(_user.IsActive ? Color.Green : Color.Red);

        var activityPanel = new Panel(new Markup($"""
            [blue]Account Activity:[/]
            • Created {GetTimeAgo(_user.CreatedAt)}
            • Last login {GetTimeAgo(_user.LastLoginAt)}
            • Account status: [{statusColor}]{statusText}[/]
            
            [blue]Quick Actions:[/]
            • View user activity logs
            • Reset user password
            • {(_user.IsActive ? "Deactivate" : "Activate")} account
            • Send notification email
            """))
            .Header("Activity & Actions")
            .BorderColor(Color.Blue);

        var layout = new Grid()
            .AddColumn()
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
        if (_user == null) return await base.HandleInputAsync(keyInfo, cancellationToken);

        switch (keyInfo.Key)
        {
            case ConsoleKey.E:
                await _toastContext.ShowInfoAsync("Edit functionality would be implemented here");
                return true;

            case ConsoleKey.T:
                _user.IsActive = !_user.IsActive;
                var statusText = _user.IsActive ? "activated" : "deactivated";
                await _toastContext.ShowSuccessAsync($"User {statusText} successfully");
                return true;

            case ConsoleKey.R:
                await _toastContext.ShowSuccessAsync("Password reset email sent to user");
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