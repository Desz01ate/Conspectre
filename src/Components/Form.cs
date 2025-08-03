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

    public bool IsValid => this._controls.All(c => c.IsValid);

    public Form(string title = "Form")
    {
        this.Title = title;
    }

    public Form AddControl(IFormControl control)
    {
        this._controls.Add(control);

        // If this is the first control, make it focused
        if (this._controls.Count == 1)
        {
            this._focusedIndex = 0;
        }

        this.UpdateFocus();
        return this;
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
        var rows = new List<IRenderable>();

        foreach (var control in this._controls)
        {
            var rendered = await control.RenderAsync();
            rows.Add(rendered);
        }

        var content = new Rows(rows);
        var panel = new Panel(content)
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

    private void MoveFocusNext()
    {
        if (this._controls.Count == 0) return;

        this._focusedIndex = (this._focusedIndex + 1) % this._controls.Count;
        this.UpdateFocus();
    }

    private void MoveFocusPrevious()
    {
        if (this._controls.Count == 0) return;

        this._focusedIndex = this._focusedIndex == 0 ? this._controls.Count - 1 : this._focusedIndex - 1;
        this.UpdateFocus();
    }

    private void UpdateFocus()
    {
        for (int i = 0; i < this._controls.Count; i++)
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
}