using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Conspectre.Abstractions;
using Conspectre.Services;
using Conspectre.Configuration;
using Conspectre.Pages;
using Spectre.Console;
using Spectre.Console.Rendering;

// Simple example demonstrating the new configuration API
var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        // New fluent configuration API
        services.AddConspectre(config =>
        {
            config.WithTheme(ConspectreThemes.Matrix)
                  .WithErrorHandling(ErrorHandlingMode.ShowToast)
                  .WithRenderSettings(render =>
                  {
                      render.WithRefreshRate(60)
                            .WithTitle("Simple Conspectre App")
                            .WithCursorVisible(false);
                  })
                  .WithInitialPage<HomePage>();
        });
    })
    .Build();

var app = host.Services.GetRequiredService<IApplicationHost>();

try
{
    await app.RunAsync();
}
finally
{
    app.Dispose();
}

// Simple home page to demonstrate the framework
public class HomePage : BasePage
{
    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;

    public override string Title => "Welcome to Conspectre";

    public HomePage(INavigationContext navigationContext, IToastContext toastContext)
    {
        this._navigationContext = navigationContext;
        this._toastContext = toastContext;
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var content = new Panel(new Markup("""
            [green]Welcome to Conspectre![/]
            
            This example demonstrates the new configuration API:
            • [yellow]Matrix theme[/] applied
            • [yellow]60 FPS[/] render rate
            • [yellow]Toast error handling[/] enabled
            
            [blue]Try these actions:[/]
            • Press [yellow]SPACE[/] to show a success toast
            • Press [yellow]E[/] to show an error toast
            • Press [yellow]ESC[/] to exit
            """))
            .Header("Configuration Demo")
            .BorderColor(Color.Lime);

        return ValueTask.FromResult<IRenderable>(content);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.Spacebar:
                await this._toastContext.ShowSuccessAsync("Success! The new configuration API is working!");
                return true;

            case ConsoleKey.E:
                await this._toastContext.ShowErrorAsync("This is an error toast handled by the new configuration!");
                return true;

            case ConsoleKey.Escape:
                await this._navigationContext.ExitAsync();
                return true;

            default:
                return await base.HandleInputAsync(keyInfo, cancellationToken);
        }
    }
}