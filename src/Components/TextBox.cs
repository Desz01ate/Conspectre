namespace Conspectre.Components;

using Abstractions;
using Spectre.Console;
using Spectre.Console.Rendering;

public class TextBox : BaseFormControl
{
    private string _text = string.Empty;
    private int _cursorPosition = 0;
    private int _maxLength = int.MaxValue;
    private bool _isPassword = false;
    private char _passwordChar = '*';
    private Func<string, Task<bool>>? _validator;

    public TextBox(string name, string label) : base(name, label)
    {
    }

    public string Text
    {
        get => this._text;
        set
        {
            var oldValue = this._text;
            this._text = value ?? string.Empty;
            this._cursorPosition = Math.Min(this._cursorPosition, this._text.Length);
            
            // Call base Value setter to avoid recursion
            base.Value = this._text;
        }
    }

    public override object? Value
    {
        get => this.Text;
        set
        {
            var newText = value?.ToString() ?? string.Empty;
            if (this._text != newText)
            {
                var oldValue = this._text;
                this._text = newText;
                this._cursorPosition = Math.Min(this._cursorPosition, this._text.Length);
                
                // Call base Value setter to trigger events
                base.Value = this._text;
            }
        }
    }

    public int MaxLength
    {
        get => this._maxLength;
        set => this._maxLength = Math.Max(0, value);
    }

    public bool IsPassword
    {
        get => this._isPassword;
        set => this._isPassword = value;
    }

    public char PasswordChar
    {
        get => this._passwordChar;
        set => this._passwordChar = value;
    }

    public string Placeholder { get; set; } = string.Empty;

    public TextBox WithMaxLength(int maxLength)
    {
        this.MaxLength = maxLength;
        return this;
    }

    public TextBox AsPassword(char passwordChar = '*')
    {
        this.IsPassword = true;
        this.PasswordChar = passwordChar;
        return this;
    }

    public TextBox WithPlaceholder(string placeholder)
    {
        this.Placeholder = placeholder;
        return this;
    }

    public TextBox WithValidator(Func<string, Task<bool>> validator)
    {
        this._validator = validator;
        return this;
    }

    public TextBox WithValidator(Func<string, bool> validator)
    {
        this._validator = text => Task.FromResult(validator(text));
        return this;
    }

    public override ValueTask<IRenderable> RenderAsync()
    {
        var displayText = this.GetDisplayText();
        var focusStyle = this.IsFocused ? "bold green" : "dim";
        var enabledStyle = this.IsEnabled ? "" : "dim";
        
        var prefix = this.IsFocused ? "[bold green]> [/]" : "  ";
        var cursor = this.IsFocused && this.IsEnabled ? "[blink bold green]|[/]" : "";
        
        var validationStyle = this.IsValid ? "" : "red";
        var borderColor = this.IsValid ? 
            (this.IsFocused ? Color.Green : Color.Grey) : 
            Color.Red;

        // Priority: validation > focus > enabled. Invalid controls show red even when focused.
        string displayStyle;
        if (string.IsNullOrEmpty(this._text) && !string.IsNullOrEmpty(this.Placeholder))
        {
            displayStyle = "dim";
        }
        else if (!this.IsValid)
        {
            displayStyle = "red";
        }
        else if (this.IsFocused)
        {
            displayStyle = "bold green";
        }
        else if (!this.IsEnabled)
        {
            displayStyle = "dim";
        }
        else
        {
            displayStyle = "";
        }
        IRenderable content = new Markup($"{prefix}[yellow]{this.Label.EscapeMarkup()}:[/] [{displayStyle}]{displayText}[/]{cursor}");

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"[red]{this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        var panel = new Panel(content)
            .BorderColor(borderColor);

        return ValueTask.FromResult<IRenderable>(panel);
    }

    protected override async Task<bool> HandleInputAsyncCore(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.Backspace:
                if (this._cursorPosition > 0)
                {
                    var oldText = this._text;
                    this._text = this._text.Remove(this._cursorPosition - 1, 1);
                    this._cursorPosition--;
                    this.OnValueChanged(oldText, this._text);
                    base.Value = this._text;
                }
                return true;

            case ConsoleKey.Delete:
                if (this._cursorPosition < this._text.Length)
                {
                    var oldText = this._text;
                    this._text = this._text.Remove(this._cursorPosition, 1);
                    this.OnValueChanged(oldText, this._text);
                    base.Value = this._text;
                }
                return true;

            case ConsoleKey.LeftArrow:
                this._cursorPosition = Math.Max(0, this._cursorPosition - 1);
                return true;

            case ConsoleKey.RightArrow:
                this._cursorPosition = Math.Min(this._text.Length, this._cursorPosition + 1);
                return true;

            case ConsoleKey.Home:
                this._cursorPosition = 0;
                return true;

            case ConsoleKey.End:
                this._cursorPosition = this._text.Length;
                return true;

            default:
                if (!char.IsControl(keyInfo.KeyChar) && this._text.Length < this._maxLength)
                {
                    var oldText = this._text;
                    this._text = this._text.Insert(this._cursorPosition, keyInfo.KeyChar.ToString());
                    this._cursorPosition++;
                    this.OnValueChanged(oldText, this._text);
                    base.Value = this._text;
                    return true;
                }
                break;
        }

        return false;
    }

    public override async Task<bool> ValidateAsync()
    {
        await base.ValidateAsync();

        if (this._validator != null)
        {
            try
            {
                var isValid = await this._validator(this.Text);
                if (!isValid)
                {
                    this.SetValidationMessage("Invalid input");
                    return false;
                }
            }
            catch (Exception ex)
            {
                this.SetValidationMessage($"Validation error: {ex.Message}");
                return false;
            }
        }

        return true;
    }

    private string GetDisplayText()
    {
        if (string.IsNullOrEmpty(this._text) && !string.IsNullOrEmpty(this.Placeholder))
        {
            return this.Placeholder.EscapeMarkup();
        }

        if (this.IsPassword)
        {
            return new string(this.PasswordChar, this._text.Length);
        }

        return this._text.EscapeMarkup();
    }
}