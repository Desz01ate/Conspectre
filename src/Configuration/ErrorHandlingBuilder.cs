namespace Conspectre.Configuration;

using Abstractions;

public sealed class ErrorHandlingBuilder
{
    private readonly ErrorHandlingConfiguration _config = new();

    public ErrorHandlingBuilder ShowToasts(bool enabled = true)
    {
        this._config.ShowToasts = enabled;
        return this;
    }

    public ErrorHandlingBuilder LogErrors(bool enabled = true)
    {
        this._config.LogErrors = enabled;
        return this;
    }

    public ErrorHandlingBuilder ThrowOnCriticalErrors(bool enabled = true)
    {
        this._config.ThrowOnCriticalErrors = enabled;
        return this;
    }

    public ErrorHandlingBuilder WithCustomHandler(Func<Exception, Task> handler)
    {
        this._config.CustomHandler = handler;
        return this;
    }

    public ErrorHandlingBuilder WithErrorPageRedirect<TErrorPage>()
        where TErrorPage : class, IPage
    {
        this._config.ErrorPageType = typeof(TErrorPage);
        return this;
    }

    public ErrorHandlingBuilder WithRetryPolicy(int maxRetries, TimeSpan delay)
    {
        this._config.MaxRetries = maxRetries;
        this._config.RetryDelay = delay;
        return this;
    }

    public ErrorHandlingBuilder FilterErrors(Func<Exception, bool> filter)
    {
        this._config.ErrorFilter = filter;
        return this;
    }

    internal ErrorHandlingConfiguration Build()
    {
        return this._config;
    }
}

public sealed class ErrorHandlingConfiguration
{
    public bool ShowToasts { get; set; } = true;
    public bool LogErrors { get; set; } = true;
    public bool ThrowOnCriticalErrors { get; set; } = true;
    public Func<Exception, Task>? CustomHandler { get; set; }
    public Type? ErrorPageType { get; set; }
    public int MaxRetries { get; set; } = 0;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    public Func<Exception, bool>? ErrorFilter { get; set; }
}