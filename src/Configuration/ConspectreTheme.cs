namespace Conspectre.Configuration;

using Spectre.Console;

public sealed class ConspectreTheme
{
    public string Name { get; set; } = string.Empty;
    public Color PrimaryColor { get; set; } = Color.Blue;
    public Color SecondaryColor { get; set; } = Color.Grey;
    public Color AccentColor { get; set; } = Color.Green;
    public Color ErrorColor { get; set; } = Color.Red;
    public Color WarningColor { get; set; } = Color.Yellow;
    public Color SuccessColor { get; set; } = Color.Green;
    public Color InfoColor { get; set; } = Color.Cyan1;
    public Color BackgroundColor { get; set; } = Color.Black;
    public Color ForegroundColor { get; set; } = Color.White;
    public Color BorderColor { get; set; } = Color.Grey;
    public Color SelectionColor { get; set; } = Color.Blue;
    public bool IsDarkTheme { get; set; } = true;
}

public static class ConspectreThemes
{
    public static ConspectreTheme Default => new()
    {
        Name = "Default",
        PrimaryColor = Color.Blue,
        SecondaryColor = Color.Grey,
        AccentColor = Color.Green,
        ErrorColor = Color.Red,
        WarningColor = Color.Yellow,
        SuccessColor = Color.Green,
        InfoColor = Color.Cyan1,
        BackgroundColor = Color.Black,
        ForegroundColor = Color.White,
        BorderColor = Color.Grey,
        SelectionColor = Color.Blue,
        IsDarkTheme = true
    };

    public static ConspectreTheme Dark => new()
    {
        Name = "Dark",
        PrimaryColor = Color.DodgerBlue1,
        SecondaryColor = Color.Grey37,
        AccentColor = Color.Lime,
        ErrorColor = Color.Red,
        WarningColor = Color.Orange1,
        SuccessColor = Color.Green,
        InfoColor = Color.Cyan1,
        BackgroundColor = Color.Black,
        ForegroundColor = Color.White,
        BorderColor = Color.Grey37,
        SelectionColor = Color.DodgerBlue1,
        IsDarkTheme = true
    };

    public static ConspectreTheme Light => new()
    {
        Name = "Light",
        PrimaryColor = Color.Blue,
        SecondaryColor = Color.Grey,
        AccentColor = Color.DarkGreen,
        ErrorColor = Color.DarkRed,
        WarningColor = Color.DarkOrange,
        SuccessColor = Color.DarkGreen,
        InfoColor = Color.DarkBlue,
        BackgroundColor = Color.White,
        ForegroundColor = Color.Black,
        BorderColor = Color.Grey,
        SelectionColor = Color.Blue,
        IsDarkTheme = false
    };

    public static ConspectreTheme Matrix => new()
    {
        Name = "Matrix",
        PrimaryColor = Color.Green,
        SecondaryColor = Color.DarkGreen,
        AccentColor = Color.Lime,
        ErrorColor = Color.Red,
        WarningColor = Color.Yellow,
        SuccessColor = Color.Green,
        InfoColor = Color.Green,
        BackgroundColor = Color.Black,
        ForegroundColor = Color.Green,
        BorderColor = Color.DarkGreen,
        SelectionColor = Color.Lime,
        IsDarkTheme = true
    };

    public static ConspectreTheme GetByName(string name)
    {
        return name.ToLowerInvariant() switch
        {
            "default" => Default,
            "dark" => Dark,
            "light" => Light,
            "matrix" => Matrix,
            _ => throw new ArgumentException($"Unknown theme: {name}", nameof(name))
        };
    }

    public static IEnumerable<ConspectreTheme> GetAll()
    {
        yield return Default;
        yield return Dark;
        yield return Light;
        yield return Matrix;
    }
}