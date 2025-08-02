namespace Conspectre.Abstractions;

public interface IPageFactory
{
    IPage CreatePage(Type pageType, object[] args);
    TPage CreatePage<TPage>(params object[] args) where TPage : class, IPage;
}