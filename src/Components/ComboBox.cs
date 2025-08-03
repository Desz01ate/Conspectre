namespace Conspectre.Components;

using Spectre.Console;
using Spectre.Console.Rendering;

public class ComboBox<T> : BaseFormControl
{
    private readonly List<ComboBoxItem<T>> _items = new();
    private int _selectedIndex = -1;
    private bool _isDropdownOpen;
    private int _maxDisplayItems = 5;

    public ComboBox(string name, string label) : base(name, label)
    {
    }

    public T? SelectedItem => this._selectedIndex >= 0 && this._selectedIndex < this._items.Count
        ? this._items[this._selectedIndex].Value
        : default;

    public override object? Value
    {
        get => this.SelectedItem;
        set
        {
            var index = this._items.FindIndex(item => EqualityComparer<T>.Default.Equals(item.Value, (T?)value));
            this._selectedIndex = index;
        }
    }

    public int MaxDisplayItems
    {
        get => this._maxDisplayItems;
        set => this._maxDisplayItems = Math.Max(1, value);
    }

    public string Placeholder { get; set; } = "Select an item...";

    public ComboBox<T> WithMaxDisplayItems(int maxItems)
    {
        this.MaxDisplayItems = maxItems;
        return this;
    }

    public ComboBox<T> WithPlaceholder(string placeholder)
    {
        this.Placeholder = placeholder;
        return this;
    }

    public ComboBox<T> AddItem(T value, string? displayText = null)
    {
        this._items.Add(new ComboBoxItem<T>(value, displayText ?? value?.ToString() ?? string.Empty));
        return this;
    }

    public ComboBox<T> AddItems(IEnumerable<T> items)
    {
        foreach (var item in items)
        {
            this.AddItem(item);
        }

        return this;
    }

    public ComboBox<T> AddItems(IEnumerable<(T Value, string DisplayText)> items)
    {
        foreach (var (value, displayText) in items)
        {
            this.AddItem(value, displayText);
        }

        return this;
    }

    public ComboBox<T> ClearItems()
    {
        this._items.Clear();
        this._selectedIndex = -1;
        this.Value = default;
        return this;
    }

    public ComboBox<T> WithStyle(FormControlStyle style)
    {
        this.Style = style;
        return this;
    }

    public ComboBox<T> WithWidth(FormControlWidth widthMode)
    {
        this.WidthMode = widthMode;
        return this;
    }

    public ComboBox<T> WithFixedWidth(int width)
    {
        this.WidthMode = FormControlWidth.Fixed;
        this.FixedWidth = width;
        return this;
    }

    public ComboBox<T> WithHeight(FormControlHeight heightMode)
    {
        this.HeightMode = heightMode;
        return this;
    }

    public ComboBox<T> WithFixedHeight(int height)
    {
        this.HeightMode = FormControlHeight.Fixed;
        this.FixedHeight = height;
        return this;
    }

    public override ValueTask<IRenderable> RenderAsync()
    {
        var displayText = this.GetDisplayText();
        var dropdownIndicator = this._isDropdownOpen ? "▲" : "▼";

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
            return this.RenderCompact(displayText, displayStyle, dropdownIndicator);
        }
        else
        {
            return this.RenderBordered(displayText, displayStyle, dropdownIndicator);
        }
    }

    private ValueTask<IRenderable> RenderCompact(string displayText, string displayStyle, string dropdownIndicator)
    {
        var prefix = this.IsFocused ? "[bold green]▶[/] " : "  ";
        var label = $"[yellow]{this.Label.EscapeMarkup()}:[/]";
        var indicator = $"[dim]{dropdownIndicator}[/]";

        var effectiveWidth = this.GetEffectiveWidth();
        string value;

        if (effectiveWidth > 0)
        {
            // Calculate available space for the value after prefix, label, and indicator
            var usedSpace = prefix.Length + this.Label.Length + 4; // +4 for ": " and " ▼"
            var valueWidth = Math.Max(5, effectiveWidth - usedSpace);

            // Truncate or pad the display text to fit
            var truncatedText = displayText.Length > valueWidth
                ? displayText[..Math.Max(0, valueWidth - 3)] + "..."
                : displayText.PadRight(valueWidth);

            value = $"[{displayStyle}]{truncatedText.EscapeMarkup()}[/]";
        }
        else
        {
            value = $"[{displayStyle}]{displayText}[/]";
        }

        IRenderable content = new Markup($"{prefix}{label} {value} {indicator}");

        if (this._isDropdownOpen && this._items.Any())
        {
            var dropdown = this.RenderDropdown();
            content = new Rows(content, dropdown);
        }

        if (!string.IsNullOrEmpty(this.ValidationMessage))
        {
            var validationText = new Markup($"    [red]✗ {this.ValidationMessage}[/]");
            content = new Rows(content, validationText);
        }

        // Apply height configuration
        content = this.ApplyHeight(content);

        return ValueTask.FromResult<IRenderable>(content);
    }

    private ValueTask<IRenderable> RenderBordered(string displayText, string displayStyle, string dropdownIndicator)
    {
        var prefix = this.IsFocused ? "[bold green]> [/]" : "  ";
        var borderColor = this.IsValid ? (this.IsFocused ? Color.Green : Color.Grey) : Color.Red;

        IRenderable content = new Markup($"{prefix}[yellow]{this.Label.EscapeMarkup()}:[/] [{displayStyle}]{displayText}[/] [dim]{dropdownIndicator}[/]");

        if (this._isDropdownOpen && this._items.Any())
        {
            var dropdown = this.RenderDropdown();
            content = new Rows(content, dropdown);
        }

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
                // Open/close dropdown
                if (!this._isDropdownOpen && this._items.Count > 0 && this._selectedIndex < 0)
                {
                    // If no item selected, start at first item
                    this._selectedIndex = 0;
                }

                this._isDropdownOpen = !this._isDropdownOpen;
                return Task.FromResult(true);

            case ConsoleKey.Enter:
                if (this._isDropdownOpen)
                {
                    // Select current item and close dropdown
                    this._isDropdownOpen = false;

                    if (this._selectedIndex >= 0 && this._selectedIndex < this._items.Count)
                    {
                        this.Value = this.SelectedItem;
                    }

                    return Task.FromResult(true);
                }
                else
                {
                    // Open dropdown
                    if (this._items.Count > 0 && this._selectedIndex < 0)
                    {
                        // If no item selected, start at first item
                        this._selectedIndex = 0;
                    }

                    this._isDropdownOpen = true;
                    return Task.FromResult(true);
                }

            case ConsoleKey.Escape:
                if (this._isDropdownOpen)
                {
                    this._isDropdownOpen = false;
                    return Task.FromResult(true);
                }

                break;

            case ConsoleKey.UpArrow:
                if (this._isDropdownOpen && this._items.Count > 0)
                {
                    if (this._selectedIndex <= 0)
                        this._selectedIndex = this._items.Count - 1;
                    else
                        this._selectedIndex--;
                    return Task.FromResult(true);
                }

                break;

            case ConsoleKey.DownArrow:
                if (this._isDropdownOpen && this._items.Count > 0)
                {
                    if (this._selectedIndex >= this._items.Count - 1)
                        this._selectedIndex = 0;
                    else
                        this._selectedIndex++;
                    return Task.FromResult(true);
                }

                break;
        }

        return Task.FromResult(false);
    }

    private string GetDisplayText()
    {
        if (this._selectedIndex >= 0 && this._selectedIndex < this._items.Count)
        {
            return this._items[this._selectedIndex].DisplayText.EscapeMarkup();
        }

        return this.Placeholder.EscapeMarkup();
    }

    private IRenderable RenderDropdown()
    {
        var displayItems = this._items.Take(this._maxDisplayItems).ToList();
        var rows = new List<IRenderable>();

        for (var i = 0; i < displayItems.Count; i++)
        {
            var item = displayItems[i];
            var isSelected = i == this._selectedIndex;
            var style = isSelected ? "bold green on grey11" : "";
            var prefix = isSelected ? "► " : "  ";

            rows.Add(new Markup($"{prefix}[{style}]{item.DisplayText.EscapeMarkup()}[/]"));
        }

        if (this._items.Count > this._maxDisplayItems)
        {
            rows.Add(new Markup("[dim]... and more[/]"));
        }

        return new Rows(rows);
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

public sealed class ComboBoxItem<T>
{
    public T Value { get; }

    public string DisplayText { get; }

    public ComboBoxItem(T value, string displayText)
    {
        this.Value = value;
        this.DisplayText = displayText;
    }
}