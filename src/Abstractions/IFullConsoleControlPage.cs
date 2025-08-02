namespace Conspectre.Abstractions;

public interface IFullConsoleControlPage : IPage
{
    Task RunAsync(CancellationToken cancellationToken = default);
}