namespace Conspectre.Components;

using Abstractions;
using Spectre.Console;
using Spectre.Console.Rendering;

public class Form : IDisposable
{
    private readonly List<IFormControl> _controls = new();
    private int _focusedIndex;
    private bool _disposed;

    public string Title { get; set; } = "Form";

    public FormControlStyle DefaultControlStyle { get; set; } = FormControlStyle.Compact;

    public int ControlSpacing { get; set; } = 1; // Default 1 empty line between controls

    public int FormPadding { get; set; } = 1; // Default 1 empty line at top and bottom

    public int? MinHeight { get; set; } // Minimum form height in lines (null = auto)

    public int? MaxHeight { get; set; } // Maximum form height in lines (null = auto)

    public bool IsValid => this._controls.All(c => c.IsValid);

    public Form(string title = "Form")
    {
        this.Title = title;
    }

    public Form AddControl(IFormControl control)
    {
        // Apply default style if control supports it
        if (control is BaseFormControl baseControl)
        {
            baseControl.Style = this.DefaultControlStyle;
        }

        this._controls.Add(control);

        // If this is the first focusable control, make it focused
        if (this._controls.Count == 1 && this.IsControlFocusable(control))
        {
            this._focusedIndex = 0;
        }
        else if (this._controls.Count > 1 && this._focusedIndex == -1)
        {
            // Find first focusable control
            for (var i = 0; i < this._controls.Count; i++)
            {
                if (!this.IsControlFocusable(this._controls[i]))
                {
                    continue;
                }

                this._focusedIndex = i;
                break;
            }
        }

        this.UpdateFocus();
        return this;
    }

    /// <summary>
    /// Adds an IRenderable component to the form. The component will be wrapped to make it compatible
    /// with the form system but will not be interactive (cannot receive focus or handle input).
    /// </summary>
    /// <param name="renderable">The IRenderable component to add</param>
    /// <param name="name">Optional name for the component (auto-generated if not provided)</param>
    /// <returns>The form instance for method chaining</returns>
    public Form AddRenderable(IRenderable renderable, string? name = null)
    {
        var wrapper = new RenderableFormItem(renderable, name);
        return this.AddControl(wrapper);
    }

    public Form AddTextBox(string name, string label, Action<TextBox>? configure = null)
    {
        var textBox = new TextBox(name, label);
        configure?.Invoke(textBox);
        return this.AddControl(textBox);
    }

    public Form AddCheckBox(string name, string label, Action<CheckBox>? configure = null)
    {
        var checkBox = new CheckBox(name, label);
        configure?.Invoke(checkBox);
        return this.AddControl(checkBox);
    }

    public Form AddComboBox<T>(string name, string label, Action<ComboBox<T>>? configure = null)
    {
        var comboBox = new ComboBox<T>(name, label);
        configure?.Invoke(comboBox);
        return this.AddControl(comboBox);
    }

    public Form AddTable<T>(string name, string label, Action<Table<T>>? configure = null) where T : class
    {
        var table = new Table<T>(name, label);
        configure?.Invoke(table);
        return this.AddControl(table);
    }

    public T? GetValue<T>(string name)
    {
        var control = this._controls.FirstOrDefault(c => c.Name == name);

        if (control?.Value is T value)
        {
            return value;
        }

        return default;
    }

    public void SetValue(string name, object? value)
    {
        var control = this._controls.FirstOrDefault(c => c.Name == name);

        if (control != null)
        {
            control.Value = value;
        }
    }

    public bool TryGetControl<T>(string name, out T? control) where T : class, IFormControl
    {
        control = this._controls.FirstOrDefault(c => c.Name == name) as T;
        return control != null;
    }

    public async ValueTask<IRenderable> RenderAsync()
    {
        // Calculate available width for controls
        var terminalWidth = Console.WindowWidth;

        // Update available width for all controls
        foreach (var control in this._controls)
        {
            if (control is BaseFormControl baseControl)
            {
                baseControl.AvailableWidth = terminalWidth;
            }
        }

        var rows = new List<IRenderable>();

        // Add padding at the start of the form
        if (this.FormPadding > 0)
        {
            for (var padding = 0; padding < this.FormPadding; padding++)
            {
                rows.Add(new Text(""));
            }
        }

        for (var i = 0; i < this._controls.Count; i++)
        {
            var control = this._controls[i];
            var rendered = await control.RenderAsync();
            rows.Add(rendered);

            // Add spacing between controls (but not after the last one)
            if (i >= this._controls.Count - 1 || this.ControlSpacing <= 0)
            {
                continue;
            }

            for (var spacing = 0; spacing < this.ControlSpacing; spacing++)
            {
                rows.Add(new Text(""));
            }
        }

        // Add padding at the end of the form
        if (this.FormPadding > 0)
        {
            for (var padding = 0; padding < this.FormPadding; padding++)
            {
                rows.Add(new Text(""));
            }
        }

        var content = new Rows(rows);

        // Apply height constraints if specified
        var finalContent = this.ApplyFormHeight(content);

        var panel = new Panel(finalContent)
                    .Header(this.Title)
                    .BorderColor(Color.Blue);

        return panel;
    }

    public async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        if (this._controls.Count == 0)
        {
            return false;
        }

        var focusedControl = this.GetFocusedControl();

        if (focusedControl != null)
        {
            var handled = await focusedControl.HandleInputAsync(keyInfo, cancellationToken);

            if (handled)
            {
                return true;
            }
        }

        // If the control didn't handle it, then handle form navigation
        switch (keyInfo.Key)
        {
            case ConsoleKey.Tab:
                if (keyInfo.Modifiers.HasFlag(ConsoleModifiers.Shift))
                {
                    this.MoveFocusPrevious();
                }
                else
                {
                    this.MoveFocusNext();
                }

                return true;

            case ConsoleKey.UpArrow:
                this.MoveFocusPrevious();
                return true;

            case ConsoleKey.DownArrow:
                this.MoveFocusNext();
                return true;
        }

        return false;
    }

    public async Task<bool> ValidateAsync()
    {
        var tasks = this._controls.Select(c => c.ValidateAsync());
        var results = await Task.WhenAll(tasks);
        return results.All(r => r);
    }

    public void Reset()
    {
        foreach (var control in this._controls)
        {
            control.Value = null;
            control.ClearValidation();
        }
    }

    public Dictionary<string, object?> GetValues()
    {
        return this._controls.ToDictionary(c => c.Name, c => c.Value);
    }

    public void SetValues(Dictionary<string, object?> values)
    {
        foreach (var (name, value) in values)
        {
            this.SetValue(name, value);
        }
    }

    public Form WithStyle(FormControlStyle style)
    {
        this.DefaultControlStyle = style;

        // Apply to existing controls
        foreach (var control in this._controls)
        {
            if (control is BaseFormControl baseControl)
            {
                baseControl.Style = style;
            }
        }

        return this;
    }

    public Form WithDefaultWidth(FormControlWidth widthMode)
    {
        foreach (var control in this._controls)
        {
            if (control is BaseFormControl baseControl)
            {
                baseControl.WidthMode = widthMode;
            }
        }

        return this;
    }

    public Form WithSpacing(int spacing)
    {
        this.ControlSpacing = Math.Max(0, spacing);
        return this;
    }

    public Form WithPadding(int padding)
    {
        this.FormPadding = Math.Max(0, padding);
        return this;
    }

    public Form WithLayout(int controlSpacing, int formPadding)
    {
        this.ControlSpacing = Math.Max(0, controlSpacing);
        this.FormPadding = Math.Max(0, formPadding);
        return this;
    }

    public Form WithCompactLayout()
    {
        this.ControlSpacing = 0;
        this.FormPadding = 0;
        return this;
    }

    public Form WithNormalLayout()
    {
        this.ControlSpacing = 1;
        this.FormPadding = 1;
        return this;
    }

    public Form WithComfortableLayout()
    {
        this.ControlSpacing = 2;
        this.FormPadding = 1;
        return this;
    }

    public Form WithMinHeight(int minHeight)
    {
        this.MinHeight = Math.Max(1, minHeight);
        return this;
    }

    public Form WithMaxHeight(int maxHeight)
    {
        this.MaxHeight = Math.Max(1, maxHeight);
        return this;
    }

    public Form WithHeight(int? minHeight, int? maxHeight)
    {
        if (minHeight.HasValue)
            this.MinHeight = Math.Max(1, minHeight.Value);
        if (maxHeight.HasValue)
            this.MaxHeight = Math.Max(1, maxHeight.Value);
        return this;
    }

    public Form AddSeparator(string? text = null)
    {
        // Add a visual separator between groups of controls
        var separator = new FormSeparator(text);
        this._controls.Add(separator);

        if (this._controls.Count == 1)
        {
            this._focusedIndex = 0;
        }

        this.UpdateFocus();
        return this;
    }

    private void MoveFocusNext()
    {
        if (this._controls.Count == 0) return;

        var startIndex = this._focusedIndex;

        do
        {
            this._focusedIndex = (this._focusedIndex + 1) % this._controls.Count;
        } while (!this.IsControlFocusable(this._controls[this._focusedIndex]) && this._focusedIndex != startIndex);

        this.UpdateFocus();
    }

    private void MoveFocusPrevious()
    {
        if (this._controls.Count == 0) return;

        var startIndex = this._focusedIndex;

        do
        {
            this._focusedIndex = this._focusedIndex == 0 ? this._controls.Count - 1 : this._focusedIndex - 1;
        } while (!this.IsControlFocusable(this._controls[this._focusedIndex]) && this._focusedIndex != startIndex);

        this.UpdateFocus();
    }

    private void UpdateFocus()
    {
        for (var i = 0; i < this._controls.Count; i++)
        {
            this._controls[i].IsFocused = i == this._focusedIndex;
        }
    }

    private IFormControl? GetFocusedControl()
    {
        return this._focusedIndex >= 0 && this._focusedIndex < this._controls.Count
            ? this._controls[this._focusedIndex]
            : null;
    }

    private bool IsControlFocusable(IFormControl control)
    {
        // FormSeparator and RenderableFormItem are not focusable
        return control is not FormSeparator and not RenderableFormItem;
    }

    public void Dispose()
    {
        if (this._disposed)
            return;

        this._disposed = true;

        foreach (var control in this._controls)
        {
            control.Dispose();
        }

        this._controls.Clear();
    }

    private IRenderable ApplyFormHeight(IRenderable content)
    {
        if (this.MinHeight == null && this.MaxHeight == null)
        {
            return content; // No height constraints
        }

        // Disable automatic height calculation for now to prevent console expansion issues
        // Height calculation with IRenderable components is complex and can cause rendering problems
        // Users should manually control form height through layout settings instead
        return content;
    }
}