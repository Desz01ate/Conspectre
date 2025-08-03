namespace Conspectre.Components;

using Spectre.Console;
using Spectre.Console.Rendering;

public class CheckBox : BaseFormControl
{
    private bool _isChecked;

    public CheckBox(string name, string label) : base(name, label)
    {
    }

    public bool IsChecked
    {
        get => this._isChecked;
        set
        {
            if (this._isChecked != value)
            {
                this._isChecked = value;
                // Call base Value setter to avoid recursion
                base.Value = value;
            }
        }
    }

    public override object? Value
    {
        get => this.IsChecked;
        set
        {
            var newValue = value is bool b ? b : bool.TryParse(value?.ToString(), out var result) && result;

            if (this._isChecked != newValue)
            {
                this._isChecked = newValue;
                // Call base Value setter to trigger events
                base.Value = newValue;
            }
        }
    }

    public string CheckedText { get; set; } = "X";

    public string UncheckedText { get; set; } = " ";

    public CheckBox WithCheckedText(string checkedText)
    {
        this.CheckedText = checkedText;
        return this;
    }

    public CheckBox WithUncheckedText(string uncheckedText)
    {
        this.UncheckedText = uncheckedText;
        return this;
    }

    public CheckBox WithStyle(FormControlStyle style)
    {
        this.Style = style;
        return this;
    }

    public CheckBox WithWidth(FormControlWidth widthMode)
    {
        this.WidthMode = widthMode;
        return this;
    }

    public CheckBox WithHeight(FormControlHeight heightMode)
    {
        this.HeightMode = heightMode;
        return this;
    }

    public CheckBox WithFixedHeight(int height)
    {
        this.HeightMode = FormControlHeight.Fixed;
        this.FixedHeight = height;
        return this;
    }

    public override ValueTask<IRenderable> RenderAsync()
    {
        var checkMark = this.IsChecked ? this.CheckedText : this.UncheckedText;
        var checkColor = this.IsChecked ? "green" : "grey";

        // Priority: validation > focus > enabled. Invalid controls show red even when focused.
        string displayStyle;

        if (!this.IsValid)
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

        if (this.Style == FormControlStyle.Compact)
        {
            return this.RenderCompact(checkMark, checkColor, displayStyle);
        }
        else
        {
            return this.RenderBordered(checkMark, checkColor, displayStyle);
        }
    }

    private ValueTask<IRenderable> RenderCompact(string checkMark, string checkColor, string displayStyle)
    {
        var prefix = this.IsFocused ? "[bold green]▶[/] " : "  ";
        var checkbox = $"[{checkColor}]{checkMark.EscapeMarkup()}[/]";
        var label = $"[{displayStyle}]{this.Label.EscapeMarkup()}[/]";

        IRenderable content = new Markup($"{prefix}{checkbox} {label}");

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"    [red]✗ {this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        // Apply height configuration
        content = this.ApplyHeight(content);

        return ValueTask.FromResult<IRenderable>(content);
    }

    private ValueTask<IRenderable> RenderBordered(string checkMark, string checkColor, string displayStyle)
    {
        var prefix = this.IsFocused ? "[bold green]> [/]" : "  ";
        var borderColor = this.IsValid ? (this.IsFocused ? Color.Green : Color.Grey) : Color.Red;

        IRenderable content = new Markup($"{prefix}[{checkColor}]{checkMark.EscapeMarkup()}[/] [{displayStyle}]{this.Label.EscapeMarkup()}[/]");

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
            case ConsoleKey.Spacebar:
            case ConsoleKey.Enter:
                var value = !this.IsChecked;
                this.IsChecked = value;
                return Task.FromResult(true);

            default:
                return Task.FromResult(false);
        }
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
        var paddingNeeded = Math.Max(0, effectiveHeight - 1);
        for (int i = 0; i < paddingNeeded; i++)
        {
            rows.Add(new Text(""));
        }

        return new Rows(rows);
    }
}