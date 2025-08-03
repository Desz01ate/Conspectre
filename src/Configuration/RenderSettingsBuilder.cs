namespace Conspectre.Configuration;

public sealed class RenderSettingsBuilder
{
    private readonly RenderSettings _settings = new();

    public RenderSettingsBuilder WithRefreshRate(int fps)
    {
        if (fps <= 0 || fps > 120)
            throw new ArgumentException("FPS must be between 1 and 120", nameof(fps));

        this._settings.RefreshRate = fps;
        return this;
    }

    public RenderSettingsBuilder WithBuffering(bool enabled = true)
    {
        this._settings.EnableBuffering = enabled;
        return this;
    }

    public RenderSettingsBuilder WithAnsiSupport(bool enabled = true)
    {
        this._settings.EnableAnsiSupport = enabled;
        return this;
    }

    public RenderSettingsBuilder WithUnicodeSupport(bool enabled = true)
    {
        this._settings.EnableUnicodeSupport = enabled;
        return this;
    }

    public RenderSettingsBuilder WithColorSupport(ColorSupport colorSupport)
    {
        this._settings.ColorSupport = colorSupport;
        return this;
    }

    public RenderSettingsBuilder WithMinimumSize(int width, int height)
    {
        if (width <= 0)
            throw new ArgumentException("Width must be positive", nameof(width));
        if (height <= 0)
            throw new ArgumentException("Height must be positive", nameof(height));

        this._settings.MinimumWidth = width;
        this._settings.MinimumHeight = height;
        return this;
    }

    public RenderSettingsBuilder WithCursorVisible(bool visible = true)
    {
        this._settings.CursorVisible = visible;
        return this;
    }

    public RenderSettingsBuilder WithTitle(string title)
    {
        this._settings.WindowTitle = title;
        return this;
    }

    internal RenderSettings Build()
    {
        return this._settings;
    }
}

public sealed class RenderSettings
{
    public int RefreshRate { get; set; } = 30; // 30 FPS default
    public bool EnableBuffering { get; set; } = true;
    public bool EnableAnsiSupport { get; set; } = true;
    public bool EnableUnicodeSupport { get; set; } = true;
    public ColorSupport ColorSupport { get; set; } = ColorSupport.TrueColor;
    public int MinimumWidth { get; set; } = 80;
    public int MinimumHeight { get; set; } = 25;
    public bool CursorVisible { get; set; } = false;
    public string WindowTitle { get; set; } = "Conspectre Application";
}

public enum ColorSupport
{
    None,
    Standard, // 16 colors
    EightBit,  // 256 colors
    TrueColor  // 24-bit colors
}