namespace Conspectre.Services;

using System.Threading.Channels;
using Abstractions;
using Commands;

public sealed class NavigationContext : INavigationContext
{
    private readonly ChannelWriter<NavigationCommand> _navigationWriter;

    public NavigationContext(ChannelWriter<NavigationCommand> navigationWriter)
    {
        this._navigationWriter = navigationWriter;
    }

    public async Task NavigateToAsync<TPage>(params object[] args)
        where TPage : class, IPage
    {
        var command = new NavigateToCommand(typeof(TPage), args);
        await this._navigationWriter.WriteAsync(command);
    }

    public async Task NavigateToAsync(Type pageType, params object[] args)
    {
        var command = new NavigateToCommand(pageType, args);
        await this._navigationWriter.WriteAsync(command);
    }

    public async Task NavigateBackAsync()
    {
        var command = new NavigateBackCommand();
        await this._navigationWriter.WriteAsync(command);
    }

    public async Task ExitAsync()
    {
        var command = new ExitCommand();
        await this._navigationWriter.WriteAsync(command);
    }

    public void Dispose()
    {
        this._navigationWriter.Complete();
    }
}