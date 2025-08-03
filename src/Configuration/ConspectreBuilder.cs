namespace Conspectre.Configuration;

using Microsoft.Extensions.DependencyInjection;
using Abstractions;

public sealed class ConspectreBuilder
{
    private readonly IServiceCollection _services;
    private readonly ConspectreConfiguration _configuration;

    internal ConspectreBuilder(IServiceCollection services)
    {
        this._services = services;
        this._configuration = new ConspectreConfiguration();
    }

    public ConspectreBuilder WithTheme(ConspectreTheme theme)
    {
        this._configuration.Theme = theme;
        return this;
    }

    public ConspectreBuilder WithTheme(string themeName)
    {
        this._configuration.Theme = ConspectreThemes.GetByName(themeName);
        return this;
    }

    public ConspectreBuilder WithGlobalShortcuts(Action<GlobalShortcutBuilder> configure)
    {
        var shortcutBuilder = new GlobalShortcutBuilder();
        configure(shortcutBuilder);
        this._configuration.GlobalShortcuts = shortcutBuilder.Build();
        return this;
    }

    public ConspectreBuilder WithErrorHandling(ErrorHandlingMode mode)
    {
        this._configuration.ErrorHandlingMode = mode;
        return this;
    }

    public ConspectreBuilder WithErrorHandling(Action<ErrorHandlingBuilder> configure)
    {
        var errorBuilder = new ErrorHandlingBuilder();
        configure(errorBuilder);
        this._configuration.ErrorHandling = errorBuilder.Build();
        return this;
    }

    public ConspectreBuilder WithInitialPage<TPage>(params object[] args)
        where TPage : class, IPage
    {
        this._configuration.InitialPageType = typeof(TPage);
        this._configuration.InitialPageArgs = args;
        return this;
    }

    public ConspectreBuilder WithInitialPage(Type pageType, params object[] args)
    {
        if (!typeof(IPage).IsAssignableFrom(pageType))
        {
            throw new ArgumentException($"Type {pageType.Name} must implement IPage.", nameof(pageType));
        }

        this._configuration.InitialPageType = pageType;
        this._configuration.InitialPageArgs = args;
        return this;
    }

    public ConspectreBuilder WithRenderSettings(Action<RenderSettingsBuilder> configure)
    {
        var renderBuilder = new RenderSettingsBuilder();
        configure(renderBuilder);
        this._configuration.RenderSettings = renderBuilder.Build();
        return this;
    }

    public ConspectreBuilder WithLogging(Action<LoggingBuilder> configure)
    {
        var loggingBuilder = new LoggingBuilder();
        configure(loggingBuilder);
        this._configuration.Logging = loggingBuilder.Build();
        return this;
    }

    internal ConspectreConfiguration Build()
    {
        return this._configuration;
    }

    internal IServiceCollection Services => this._services;
}