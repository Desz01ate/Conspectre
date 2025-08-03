namespace Conspectre.Configuration;

using Abstractions;

public sealed class GlobalShortcutBuilder
{
    private readonly List<GlobalShortcut> _shortcuts = new();

    public GlobalShortcutBuilder Add(string key, Func<Task> handler)
    {
        this._shortcuts.Add(new GlobalShortcut(key, handler));
        return this;
    }

    public GlobalShortcutBuilder Add(string key, Func<Task> handler, string description)
    {
        this._shortcuts.Add(new GlobalShortcut(key, handler, description));
        return this;
    }

    public GlobalShortcutBuilder Add(ConsoleKey key, Func<Task> handler)
    {
        this._shortcuts.Add(new GlobalShortcut(key.ToString(), handler));
        return this;
    }

    public GlobalShortcutBuilder Add(ConsoleKey key, ConsoleModifiers modifiers, Func<Task> handler)
    {
        var keyString = FormatKeyString(key, modifiers);
        this._shortcuts.Add(new GlobalShortcut(keyString, handler));
        return this;
    }

    public GlobalShortcutBuilder Add(ConsoleKey key, ConsoleModifiers modifiers, Func<Task> handler, string description)
    {
        var keyString = FormatKeyString(key, modifiers);
        this._shortcuts.Add(new GlobalShortcut(keyString, handler, description));
        return this;
    }

    public GlobalShortcutBuilder AddPreset(GlobalShortcutPreset preset, INavigationContext navigationContext)
    {
        switch (preset)
        {
            case GlobalShortcutPreset.StandardNavigation:
                Add("Escape", () => navigationContext.NavigateBackAsync(), "Navigate back");
                Add("Ctrl+Q", () => navigationContext.ExitAsync(), "Exit application");
                break;

            case GlobalShortcutPreset.StandardEditing:
                Add("Ctrl+Z", () => Task.CompletedTask, "Undo"); // Placeholder
                Add("Ctrl+Y", () => Task.CompletedTask, "Redo"); // Placeholder
                Add("Ctrl+C", () => Task.CompletedTask, "Copy"); // Placeholder
                Add("Ctrl+V", () => Task.CompletedTask, "Paste"); // Placeholder
                break;

            case GlobalShortcutPreset.Help:
                Add("F1", () => Task.CompletedTask, "Show help"); // Placeholder
                Add("Ctrl+?", () => Task.CompletedTask, "Show shortcuts"); // Placeholder
                break;
        }
        return this;
    }

    private static string FormatKeyString(ConsoleKey key, ConsoleModifiers modifiers)
    {
        var parts = new List<string>();

        if (modifiers.HasFlag(ConsoleModifiers.Control))
            parts.Add("Ctrl");
        if (modifiers.HasFlag(ConsoleModifiers.Alt))
            parts.Add("Alt");
        if (modifiers.HasFlag(ConsoleModifiers.Shift))
            parts.Add("Shift");

        parts.Add(key.ToString());

        return string.Join("+", parts);
    }

    internal GlobalShortcutCollection Build()
    {
        return new GlobalShortcutCollection(this._shortcuts);
    }
}

public enum GlobalShortcutPreset
{
    StandardNavigation,
    StandardEditing,
    Help
}

public sealed class GlobalShortcut
{
    public string Key { get; }
    public Func<Task> Handler { get; }
    public string Description { get; }

    public GlobalShortcut(string key, Func<Task> handler, string description = "")
    {
        this.Key = key;
        this.Handler = handler;
        this.Description = description;
    }
}

public sealed class GlobalShortcutCollection
{
    private readonly Dictionary<string, GlobalShortcut> _shortcuts;

    public GlobalShortcutCollection()
    {
        this._shortcuts = new Dictionary<string, GlobalShortcut>(StringComparer.OrdinalIgnoreCase);
    }

    public GlobalShortcutCollection(IEnumerable<GlobalShortcut> shortcuts)
    {
        this._shortcuts = shortcuts.ToDictionary(s => s.Key, StringComparer.OrdinalIgnoreCase);
    }

    public bool TryGetShortcut(string key, out GlobalShortcut? shortcut)
    {
        return this._shortcuts.TryGetValue(key, out shortcut);
    }

    public IEnumerable<GlobalShortcut> GetAll()
    {
        return this._shortcuts.Values;
    }

    public void Add(GlobalShortcut shortcut)
    {
        this._shortcuts[shortcut.Key] = shortcut;
    }

    public bool Remove(string key)
    {
        return this._shortcuts.Remove(key);
    }
}