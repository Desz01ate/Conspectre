namespace Conspectre.Abstractions;

public interface INavigationContext
{
    Task NavigateToAsync<TPage>(params object[] args) where TPage : class, IPage;
    Task NavigateToAsync(Type pageType, params object[] args);
    Task NavigateBackAsync();
    Task ExitAsync();
}