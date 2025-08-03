namespace Conspectre.Abstractions;

using Spectre.Console.Rendering;

public interface IFormControl : IDisposable
{
    string Name { get; }
    string Label { get; }
    object? Value { get; set; }
    bool IsValid { get; }
    bool IsFocused { get; set; }
    bool IsEnabled { get; set; }
    string ValidationMessage { get; }

    ValueTask<IRenderable> RenderAsync();
    Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default);
    Task<bool> ValidateAsync();
    void SetValidationMessage(string message);
    void ClearValidation();

    event EventHandler<FormControlValueChangedEventArgs>? ValueChanged;
    event EventHandler<FormControlValidationEventArgs>? ValidationChanged;
}

public sealed class FormControlValueChangedEventArgs : EventArgs
{
    public object? OldValue { get; }
    public object? NewValue { get; }

    public FormControlValueChangedEventArgs(object? oldValue, object? newValue)
    {
        this.OldValue = oldValue;
        this.NewValue = newValue;
    }
}

public sealed class FormControlValidationEventArgs : EventArgs
{
    public bool IsValid { get; }
    public string ValidationMessage { get; }

    public FormControlValidationEventArgs(bool isValid, string validationMessage)
    {
        this.IsValid = isValid;
        this.ValidationMessage = validationMessage;
    }
}