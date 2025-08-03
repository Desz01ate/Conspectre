namespace Conspectre.Components;

using Spectre.Console;
using Spectre.Console.Rendering;

public class TextBox : BaseFormControl
{
    private string _text = string.Empty;
    private int _cursorPosition;
    private int _maxLength = int.MaxValue;
    private bool _isPassword;
    private const char PasswordChar = '*';
    private Func<string, Task<bool>>? _validator;

    public TextBox(string name, string label) : base(name, label)
    {
    }

    public string Text
    {
        get => this._text;
        set
        {
            this._text = value;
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

    public string Placeholder { get; set; } = string.Empty;

    public TextBox WithMaxLength(int maxLength)
    {
        this.MaxLength = maxLength;
        return this;
    }

    public TextBox AsPassword()
    {
        this.IsPassword = true;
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

    public TextBox WithStyle(FormControlStyle style)
    {
        this.Style = style;
        return this;
    }

    public TextBox WithWidth(FormControlWidth widthMode)
    {
        this.WidthMode = widthMode;
        return this;
    }

    public TextBox WithFixedWidth(int width)
    {
        this.WidthMode = FormControlWidth.Fixed;
        this.FixedWidth = width;
        return this;
    }

    public TextBox WithHeight(FormControlHeight heightMode)
    {
        this.HeightMode = heightMode;
        return this;
    }

    public TextBox WithFixedHeight(int height)
    {
        this.HeightMode = FormControlHeight.Fixed;
        this.FixedHeight = height;
        return this;
    }

    public override ValueTask<IRenderable> RenderAsync()
    {
        var displayText = this.GetDisplayText();
        var cursor = this.IsFocused && this.IsEnabled ? "[bold green]█[/]" : "";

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

        return this.Style == FormControlStyle.Compact
            ? this.RenderCompact(displayText, displayStyle, cursor)
            : this.RenderBordered(displayText, displayStyle, cursor);
    }

    private ValueTask<IRenderable> RenderCompact(string displayText, string displayStyle, string cursor)
    {
        var prefix = this.IsFocused ? "[bold green]▶[/] " : "  ";
        var label = $"[yellow]{this.Label.EscapeMarkup()}:[/]";

        var effectiveWidth = this.GetEffectiveWidth();
        string value;

        // Handle empty text with placeholder
        var isShowingPlaceholder = string.IsNullOrEmpty(this._text) && !string.IsNullOrEmpty(this.Placeholder);
        var actualText = isShowingPlaceholder ? "" : (this._isPassword ? new string(PasswordChar, this._text.Length) : this._text);

        if (effectiveWidth > 0)
        {
            // Calculate available space for the value after prefix and label
            var usedSpace = prefix.Length + this.Label.Length + 2; // +2 for ": "
            var valueWidth = Math.Max(5, effectiveWidth - usedSpace);

            if (isShowingPlaceholder)
            {
                // Show placeholder with cursor at beginning
                var placeholderMarkup = $"[dim]{this.Placeholder.EscapeMarkup()}[/]";
                value = $"{cursor}{placeholderMarkup}";

                // Pad if needed
                if (this.Placeholder.Length < valueWidth)
                {
                    var padding = new string(' ', valueWidth - this.Placeholder.Length);
                    value += $"[dim]{padding}[/]";
                }
            }
            else if (actualText.Length > valueWidth)
            {
                // Text is too long - truncate and show ellipsis
                var truncatedText = actualText[..Math.Max(0, valueWidth - 3)] + "...";
                value = $"[{displayStyle}]{truncatedText.EscapeMarkup()}[/]";
            }
            else
            {
                // Text fits - show cursor at actual position within the text
                var textBeforeCursor = actualText[..Math.Min(this._cursorPosition, actualText.Length)];
                var textAfterCursor = actualText[Math.Min(this._cursorPosition, actualText.Length)..];

                // Build the value with cursor properly positioned
                var beforeMarkup = string.IsNullOrEmpty(textBeforeCursor) ? "" : $"[{displayStyle}]{textBeforeCursor.EscapeMarkup()}[/]";
                var afterMarkup = string.IsNullOrEmpty(textAfterCursor) ? "" : $"[{displayStyle}]{textAfterCursor.EscapeMarkup()}[/]";

                value = $"{beforeMarkup}{cursor}{afterMarkup}";

                // Pad the entire field if needed
                var totalContentLength = textBeforeCursor.Length + textAfterCursor.Length;

                if (totalContentLength < valueWidth)
                {
                    var padding = new string(' ', valueWidth - totalContentLength);
                    value += $"[dim]{padding}[/]";
                }
            }
        }
        else
        {
            // No width constraint - show cursor at actual position
            if (isShowingPlaceholder)
            {
                var placeholderMarkup = $"[dim]{this.Placeholder.EscapeMarkup()}[/]";
                value = $"{cursor}{placeholderMarkup}";
            }
            else
            {
                var textBeforeCursor = actualText[..Math.Min(this._cursorPosition, actualText.Length)];
                var textAfterCursor = actualText[Math.Min(this._cursorPosition, actualText.Length)..];

                var beforeMarkup = string.IsNullOrEmpty(textBeforeCursor) ? "" : $"[{displayStyle}]{textBeforeCursor.EscapeMarkup()}[/]";
                var afterMarkup = string.IsNullOrEmpty(textAfterCursor) ? "" : $"[{displayStyle}]{textAfterCursor.EscapeMarkup()}[/]";

                value = $"{beforeMarkup}{cursor}{afterMarkup}";
            }
        }

        IRenderable content = new Markup($"{prefix}{label} {value}");

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"    [red]✗ {this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        // Apply height configuration
        content = this.ApplyHeight(content);

        return ValueTask.FromResult(content);
    }

    private ValueTask<IRenderable> RenderBordered(string displayText, string displayStyle, string cursor)
    {
        var prefix = this.IsFocused ? "[bold green]> [/]" : "  ";
        var borderColor = this.IsValid ? (this.IsFocused ? Color.Green : Color.Grey) : Color.Red;

        IRenderable content = new Markup($"{prefix}[yellow]{this.Label.EscapeMarkup()}:[/] [{displayStyle}]{displayText}[/]{cursor}");

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"[red]{this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        var panel = new Panel(content)
            .BorderColor(borderColor);

        // Apply height configuration to the panel
        var finalContent = this.ApplyHeight(panel);

        return ValueTask.FromResult<IRenderable>(finalContent);
    }

    protected override Task<bool> HandleInputAsyncCore(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken)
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

                return Task.FromResult(true);

            case ConsoleKey.Delete:
                if (this._cursorPosition < this._text.Length)
                {
                    var oldText = this._text;
                    this._text = this._text.Remove(this._cursorPosition, 1);
                    this.OnValueChanged(oldText, this._text);
                    base.Value = this._text;
                }

                return Task.FromResult(true);

            case ConsoleKey.LeftArrow:
                this._cursorPosition = Math.Max(0, this._cursorPosition - 1);
                return Task.FromResult(true);

            case ConsoleKey.RightArrow:
                this._cursorPosition = Math.Min(this._text.Length, this._cursorPosition + 1);
                return Task.FromResult(true);

            case ConsoleKey.Home:
                this._cursorPosition = 0;
                return Task.FromResult(true);

            case ConsoleKey.End:
                this._cursorPosition = this._text.Length;
                return Task.FromResult(true);

            default:
                if (!char.IsControl(keyInfo.KeyChar) && this._text.Length < this._maxLength)
                {
                    var oldText = this._text;
                    this._text = this._text.Insert(this._cursorPosition, keyInfo.KeyChar.ToString());
                    this._cursorPosition++;
                    this.OnValueChanged(oldText, this._text);
                    base.Value = this._text;
                    return Task.FromResult(true);
                }

                break;
        }

        return Task.FromResult(false);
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
            return new string(PasswordChar, this._text.Length);
        }

        return this._text.EscapeMarkup();
    }

    private IRenderable ApplyHeight(IRenderable content)
    {
        var effectiveHeight = this.GetEffectiveHeight();

        if (effectiveHeight <= 0)
        {
            return content; // Auto height - use natural content height
        }

        // For fixed height, we need to pad the content to reach the desired height
        var rows = new List<IRenderable> { content };

        // Add empty lines to reach the fixed height
        // Note: We subtract 1 because the content itself takes 1 line
        var paddingNeeded = Math.Max(0, effectiveHeight - 1);

        for (int i = 0; i < paddingNeeded; i++)
        {
            rows.Add(new Text(""));
        }

        return new Rows(rows);
    }
}