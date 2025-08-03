namespace Conspectre.Components;

using Abstractions;
using Spectre.Console.Rendering;

public abstract class BaseFormControl : IFormControl
{
    private object? _value;
    private bool _isFocused;
    private bool _isEnabled = true;
    private string _validationMessage = string.Empty;

    protected BaseFormControl(string name, string label)
    {
        this.Name = name;
        this.Label = label;
    }

    public string Name { get; }
    public string Label { get; }

    public virtual object? Value
    {
        get => this._value;
        set
        {
            var oldValue = this._value;
            this._value = value;
            this.OnValueChanged(oldValue, value);
        }
    }

    public virtual bool IsValid { get; private set; } = true;

    public bool IsFocused
    {
        get => this._isFocused;
        set
        {
            this._isFocused = value;
            this.OnFocusChanged();
        }
    }

    public bool IsEnabled
    {
        get => this._isEnabled;
        set
        {
            this._isEnabled = value;
            this.OnEnabledChanged();
        }
    }

    public string ValidationMessage
    {
        get => this._validationMessage;
        private set
        {
            this._validationMessage = value;
            this.IsValid = string.IsNullOrEmpty(value);
        }
    }

    public abstract ValueTask<IRenderable> RenderAsync();

    public virtual Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        if (!this.IsEnabled)
            return Task.FromResult(false);

        return this.HandleInputAsyncCore(keyInfo, cancellationToken);
    }

    protected abstract Task<bool> HandleInputAsyncCore(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken);

    public virtual Task<bool> ValidateAsync()
    {
        this.ClearValidation();
        return Task.FromResult(true);
    }

    public void SetValidationMessage(string message)
    {
        this.ValidationMessage = message;
        this.OnValidationChanged();
    }

    public void ClearValidation()
    {
        this.ValidationMessage = string.Empty;
        this.OnValidationChanged();
    }

    protected virtual void OnValueChanged(object? oldValue, object? newValue)
    {
        this.ValueChanged?.Invoke(this, new FormControlValueChangedEventArgs(oldValue, newValue));
        
        // Clear validation on value change to allow user to correct input
        this.ClearValidation();
    }

    protected virtual void OnFocusChanged()
    {
        // Override in derived classes if needed
    }

    protected virtual void OnEnabledChanged()
    {
        // Override in derived classes if needed
    }

    protected virtual void OnValidationChanged()
    {
        this.ValidationChanged?.Invoke(this, new FormControlValidationEventArgs(this.IsValid, this.ValidationMessage));
    }

    public event EventHandler<FormControlValueChangedEventArgs>? ValueChanged;
    public event EventHandler<FormControlValidationEventArgs>? ValidationChanged;

    public virtual void Dispose()
    {
        // Base implementation does nothing
    }
}