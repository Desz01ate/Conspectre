namespace Conspectre.Configuration;

public sealed class ConspectreConfiguration
{
    public ConspectreTheme Theme { get; set; } = ConspectreThemes.Default;
    public GlobalShortcutCollection GlobalShortcuts { get; set; } = new();
    public ErrorHandlingMode ErrorHandlingMode { get; set; } = ErrorHandlingMode.ShowToast;
    public ErrorHandlingConfiguration? ErrorHandling { get; set; }
    public Type? InitialPageType { get; set; }
    public object[] InitialPageArgs { get; set; } = Array.Empty<object>();
    public RenderSettings RenderSettings { get; set; } = new();
    public LoggingConfiguration Logging { get; set; } = new();
}

public enum ErrorHandlingMode
{
    ShowToast,
    ThrowException,
    LogOnly,
    Custom
}