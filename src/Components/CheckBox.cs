namespace Conspectre.Components;

using Spectre.Console;
using Spectre.Console.Rendering;

public class CheckBox : BaseFormControl
{
    private bool _isChecked = false;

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

    public override ValueTask<IRenderable> RenderAsync()
    {
        var focusStyle = this.IsFocused ? "bold green" : "dim";
        var enabledStyle = this.IsEnabled ? "" : "dim";
        
        var prefix = this.IsFocused ? "[bold green]> [/]" : "  ";
        var checkMark = this.IsChecked ? this.CheckedText : this.UncheckedText;
        var checkColor = this.IsChecked ? "green" : "grey";
        
        var validationStyle = this.IsValid ? "" : "red";
        var borderColor = this.IsValid ? 
            (this.IsFocused ? Color.Green : Color.Grey) : 
            Color.Red;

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
        IRenderable content = new Markup($"{prefix}[{checkColor}]{checkMark.EscapeMarkup()}[/] [{displayStyle}]{this.Label.EscapeMarkup()}[/]");

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"[red]{this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        return ValueTask.FromResult<IRenderable>(content);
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
}