namespace Conspectre.Configuration;

using Microsoft.Extensions.Logging;

public sealed class LoggingBuilder
{
    private readonly LoggingConfiguration _config = new();

    public LoggingBuilder WithMinimumLevel(LogLevel level)
    {
        this._config.MinimumLevel = level;
        return this;
    }

    public LoggingBuilder EnablePageLifecycleLogging(bool enabled = true)
    {
        this._config.LogPageLifecycle = enabled;
        return this;
    }

    public LoggingBuilder EnableNavigationLogging(bool enabled = true)
    {
        this._config.LogNavigation = enabled;
        return this;
    }

    public LoggingBuilder EnableInputLogging(bool enabled = true)
    {
        this._config.LogInput = enabled;
        return this;
    }

    public LoggingBuilder EnableRenderLogging(bool enabled = true)
    {
        this._config.LogRendering = enabled;
        return this;
    }

    public LoggingBuilder EnablePerformanceLogging(bool enabled = true)
    {
        this._config.LogPerformance = enabled;
        return this;
    }

    public LoggingBuilder WithCustomCategory(string category, LogLevel level)
    {
        this._config.CustomCategories[category] = level;
        return this;
    }

    internal LoggingConfiguration Build()
    {
        return this._config;
    }
}

public sealed class LoggingConfiguration
{
    public LogLevel MinimumLevel { get; set; } = LogLevel.Warning;
    public bool LogPageLifecycle { get; set; } = false;
    public bool LogNavigation { get; set; } = false;
    public bool LogInput { get; set; } = false;
    public bool LogRendering { get; set; } = false;
    public bool LogPerformance { get; set; } = false;
    public Dictionary<string, LogLevel> CustomCategories { get; set; } = new();
}