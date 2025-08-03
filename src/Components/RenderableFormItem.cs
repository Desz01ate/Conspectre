namespace Conspectre.Components;

using Abstractions;
using Spectre.Console.Rendering;

/// <summary>
/// Wrapper that allows IRenderable components to be used in forms alongside IFormControl components.
/// This wrapper makes non-interactive components compatible with the form system.
/// </summary>
public class RenderableFormItem : IFormControl
{
    private readonly IRenderable _renderable;
    private readonly string _name;
    private bool _disposed;

    public RenderableFormItem(IRenderable renderable, string? name = null)
    {
        this._renderable = renderable ?? throw new ArgumentNullException(nameof(renderable));
        this._name = name ?? Guid.NewGuid().ToString();
    }

    public string Name => this._name;

    public string Label => string.Empty; // Non-interactive items don't have labels

    public object? Value { get; set; } // Non-interactive items don't have values

    public bool IsValid => true; // Non-interactive items are always valid

    public bool IsFocused { get; set; } // Can be focused but doesn't handle input

    public bool IsEnabled { get; set; } = true;

    public string ValidationMessage => string.Empty; // Non-interactive items don't validate

    public ValueTask<IRenderable> RenderAsync()
    {
        return ValueTask.FromResult(this._renderable);
    }

    public Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        // Non-interactive items don't handle input - always return false to let form handle navigation
        return Task.FromResult(false);
    }

    public Task<bool> ValidateAsync()
    {
        // Non-interactive items are always valid
        return Task.FromResult(true);
    }

    public void SetValidationMessage(string message)
    {
        // Non-interactive items don't support validation messages
    }

    public void ClearValidation()
    {
        // Nothing to clear for non-interactive items
    }

    public event EventHandler<FormControlValueChangedEventArgs>? ValueChanged;

    public event EventHandler<FormControlValidationEventArgs>? ValidationChanged;

    public void Dispose()
    {
        if (this._disposed)
            return;

        this._disposed = true;

        // If the wrapped renderable is disposable, dispose it
        if (this._renderable is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}