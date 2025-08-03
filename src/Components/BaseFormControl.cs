namespace Conspectre.Components;

using Abstractions;
using Spectre.Console.Rendering;

public enum FormControlStyle
{
    Compact,
    Bordered
}

public enum FormControlWidth
{
    Auto, // Size to content
    Fill, // Fill available space
    Fixed // Fixed width in characters
}

public enum FormControlHeight
{
    Auto, // Size to content (single line for most controls)
    Fixed // Fixed height in lines
}

public abstract class BaseFormControl : IFormControl
{
    private object? _value;
    private bool _isFocused;
    private bool _isEnabled = true;
    private string _validationMessage = string.Empty;
    private FormControlStyle _style = FormControlStyle.Compact;
    private FormControlWidth _widthMode = FormControlWidth.Auto;
    private int _fixedWidth = 20;
    private int _availableWidth = 80;
    private FormControlHeight _heightMode = FormControlHeight.Auto;
    private int _fixedHeight = 3;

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

    public FormControlStyle Style
    {
        get => this._style;
        set => this._style = value;
    }

    public FormControlWidth WidthMode
    {
        get => this._widthMode;
        set => this._widthMode = value;
    }

    public int FixedWidth
    {
        get => this._fixedWidth;
        set => this._fixedWidth = Math.Max(1, value);
    }

    public int AvailableWidth
    {
        get => this._availableWidth;
        set => this._availableWidth = Math.Max(1, value);
    }

    public FormControlHeight HeightMode
    {
        get => this._heightMode;
        set => this._heightMode = value;
    }

    public int FixedHeight
    {
        get => this._fixedHeight;
        set => this._fixedHeight = Math.Max(1, value);
    }

    protected int GetEffectiveWidth()
    {
        return this._widthMode switch
        {
            FormControlWidth.Auto => -1, // Let content determine width
            FormControlWidth.Fill => this._availableWidth,
            FormControlWidth.Fixed => this._fixedWidth,
            _ => -1
        };
    }

    protected int GetEffectiveHeight()
    {
        return this._heightMode switch
        {
            FormControlHeight.Auto => -1, // Let content determine height
            FormControlHeight.Fixed => this._fixedHeight,
            _ => -1
        };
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