namespace Conspectre.Components;

using Abstractions;
using Spectre.Console;
using Spectre.Console.Rendering;

public class FormSeparator : IFormControl
{
    private readonly string? _text;

    public FormSeparator(string? text = null)
    {
        this._text = text;
        this.Name = $"separator_{Guid.NewGuid():N}";
        this.Label = "";
    }

    public string Name { get; }

    public string Label { get; }

    public object? Value { get; set; }

    public bool IsValid => true;

    public bool IsFocused { get; set; }

    public bool IsEnabled { get; set; } = true;

    public string ValidationMessage => "";

    public ValueTask<IRenderable> RenderAsync()
    {
        if (!string.IsNullOrEmpty(this._text))
        {
            // Render separator with text label
            var rule = new Rule($"[dim]{this._text}[/]")
            {
                Justification = Justify.Left,
                Style = Style.Parse("dim")
            };
            return ValueTask.FromResult<IRenderable>(rule);
        }
        else
        {
            // Render simple line separator
            var rule = new Rule()
            {
                Style = Style.Parse("dim")
            };
            return ValueTask.FromResult<IRenderable>(rule);
        }
    }

    public Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        // Separators don't handle input
        return Task.FromResult(false);
    }

    public Task<bool> ValidateAsync()
    {
        // Separators are always valid
        return Task.FromResult(true);
    }

    public void SetValidationMessage(string message)
    {
        // Separators don't have validation
    }

    public void ClearValidation()
    {
        // Separators don't have validation
    }

#pragma warning disable CS0067 // Events are never used in separators
    public event EventHandler<FormControlValueChangedEventArgs>? ValueChanged;

    public event EventHandler<FormControlValidationEventArgs>? ValidationChanged;
#pragma warning restore CS0067

    public void Dispose()
    {
        // Nothing to dispose
    }
}