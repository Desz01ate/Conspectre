namespace Conspectre.Pages;

using Abstractions;
using Spectre.Console;
using Spectre.Console.Rendering;

public abstract class BasePage : IPage, IInputHandler
{
    public abstract string Title { get; }

    public virtual ValueTask<IRenderable> RenderHeaderAsync()
    {
        return ValueTask.FromResult<IRenderable>(new Markup($"[bold blue]{this.Title}[/]"));
    }

    public abstract ValueTask<IRenderable> RenderBodyAsync();

    public virtual ValueTask<IRenderable> RenderFooterAsync()
    {
        return ValueTask.FromResult<IRenderable>(new Markup("[dim]Press [yellow]ESC[/] to go back, [yellow]Ctrl+Q[/] to quit[/]"));
    }

    public virtual ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        return ValueTask.CompletedTask;
    }

    public virtual Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }

    public virtual void Dispose()
    {
        // Base implementation does nothing
    }
}