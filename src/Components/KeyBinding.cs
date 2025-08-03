namespace Conspectre.Components;

public delegate Task<bool> KeyActionDelegate(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken);

public class KeyBinding
{
    public ConsoleKey Key { get; }
    public ConsoleModifiers Modifiers { get; }
    public KeyActionDelegate Action { get; }
    public string? Description { get; }

    public KeyBinding(ConsoleKey key, KeyActionDelegate action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        this.Key = key;
        this.Modifiers = modifiers;
        this.Action = action;
        this.Description = description;
    }

    public bool Matches(ConsoleKeyInfo keyInfo)
    {
        return keyInfo.Key == this.Key && keyInfo.Modifiers == this.Modifiers;
    }
}

public class KeyBindingCollection
{
    private readonly Dictionary<string, KeyBinding> _bindings = new();

    public void Add(string name, ConsoleKey key, KeyActionDelegate action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        var binding = new KeyBinding(key, action, modifiers, description);
        this._bindings[name] = binding;
    }

    public void Add(string name, KeyBinding binding)
    {
        this._bindings[name] = binding;
    }

    public void Remove(string name)
    {
        this._bindings.Remove(name);
    }

    public bool TryGetBinding(string name, out KeyBinding? binding)
    {
        return this._bindings.TryGetValue(name, out binding);
    }

    public async Task<bool> TryExecuteAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        foreach (var binding in this._bindings.Values)
        {
            if (binding.Matches(keyInfo))
            {
                return await binding.Action(keyInfo, cancellationToken);
            }
        }
        return false;
    }

    public IEnumerable<KeyBinding> GetAllBindings()
    {
        return this._bindings.Values;
    }

    public IEnumerable<(string Name, KeyBinding Binding)> GetNamedBindings()
    {
        return this._bindings.Select(kvp => (kvp.Key, kvp.Value));
    }

    public void Clear()
    {
        this._bindings.Clear();
    }
}

public class KeyBindingBuilder<T> where T : class
{
    private readonly KeyBindingCollection _bindings = new();
    private readonly T _component;

    public KeyBindingBuilder(T component)
    {
        this._component = component;
    }

    public KeyBindingBuilder<T> Bind(string name, ConsoleKey key, Func<T, Task<bool>> action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        KeyActionDelegate actionDelegate = (keyInfo, cancellationToken) => action(this._component);
        this._bindings.Add(name, key, actionDelegate, modifiers, description);
        return this;
    }

    public KeyBindingBuilder<T> Bind(string name, ConsoleKey key, Func<T, ConsoleKeyInfo, Task<bool>> action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        KeyActionDelegate actionDelegate = (keyInfo, cancellationToken) => action(this._component, keyInfo);
        this._bindings.Add(name, key, actionDelegate, modifiers, description);
        return this;
    }

    public KeyBindingBuilder<T> Bind(string name, ConsoleKey key, Action<T> action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        KeyActionDelegate actionDelegate = (keyInfo, cancellationToken) =>
        {
            action(this._component);
            return Task.FromResult(true);
        };
        this._bindings.Add(name, key, actionDelegate, modifiers, description);
        return this;
    }

    public KeyBindingBuilder<T> Bind(string name, ConsoleKey key, KeyActionDelegate action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        this._bindings.Add(name, key, action, modifiers, description);
        return this;
    }

    public KeyBindingBuilder<T> BindSync(string name, ConsoleKey key, Func<T, bool> action, ConsoleModifiers modifiers = ConsoleModifiers.None, string? description = null)
    {
        KeyActionDelegate actionDelegate = (keyInfo, cancellationToken) => Task.FromResult(action(this._component));
        this._bindings.Add(name, key, actionDelegate, modifiers, description);
        return this;
    }

    public KeyBindingBuilder<T> Remove(string name)
    {
        this._bindings.Remove(name);
        return this;
    }

    public KeyBindingBuilder<T> Clear()
    {
        this._bindings.Clear();
        return this;
    }

    public KeyBindingBuilder<T> Configure(Action<KeyBindingBuilder<T>> configure)
    {
        configure(this);
        return this;
    }

    public KeyBindingCollection Build()
    {
        return this._bindings;
    }

    internal KeyBindingCollection GetBindings()
    {
        return this._bindings;
    }
}

public static class KeyBindingExtensions
{
    public static string GetKeyDisplayName(this ConsoleKey key, ConsoleModifiers modifiers = ConsoleModifiers.None)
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

    public static string GetDescription(this KeyBinding binding)
    {
        var keyName = binding.Key.GetKeyDisplayName(binding.Modifiers);
        return binding.Description != null ? $"{keyName}: {binding.Description}" : keyName;
    }
}