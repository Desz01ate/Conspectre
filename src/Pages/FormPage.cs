namespace Conspectre.Pages;

using Abstractions;
using Components;
using Spectre.Console;
using Spectre.Console.Rendering;

public abstract class FormPage : BasePage
{
    protected Form Form { get; private set; }

    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;

    protected FormPage(INavigationContext navigationContext, IToastContext toastContext, string formTitle = "Form")
    {
        this._navigationContext = navigationContext;
        this._toastContext = toastContext;
        this.Form = new Form(formTitle);
    }

    protected abstract void ConfigureForm(Form form);

    public override async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        this.ConfigureForm(this.Form);
        await base.InitializeAsync(cancellationToken);
    }

    public override async ValueTask<IRenderable> RenderBodyAsync()
    {
        var formContent = await this.Form.RenderAsync();
        var additionalContent = await this.RenderAdditionalContentAsync();

        if (additionalContent != null)
        {
            return new Rows(formContent, additionalContent);
        }

        return formContent;
    }

    protected virtual ValueTask<IRenderable?> RenderAdditionalContentAsync()
    {
        return ValueTask.FromResult<IRenderable?>(null);
    }

    public override ValueTask<IRenderable> RenderFooterAsync()
    {
        var footer = new Markup("""
                                [yellow]TAB/↑↓[/] Navigate | [yellow]F2[/] Submit | [yellow]F5[/] Reset | [yellow]ESC[/] Cancel
                                """);
        return ValueTask.FromResult<IRenderable>(footer);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.F2:
                await this.SubmitFormAsync();
                return true;

            case ConsoleKey.Escape:
                await this.CancelFormAsync();
                return true;

            case ConsoleKey.F5:
                this.Form.Reset();
                await this._toastContext.ShowInfoAsync("Form reset");
                return true;
        }

        // Let the form handle the input first
        var handled = await this.Form.HandleInputAsync(keyInfo, cancellationToken);

        if (handled)
        {
            return true;
        }

        // Fall back to base handling
        return await base.HandleInputAsync(keyInfo, cancellationToken);
    }

    protected virtual async Task SubmitFormAsync()
    {
        var isValid = await this.Form.ValidateAsync();

        if (!isValid)
        {
            await this._toastContext.ShowErrorAsync("Please fix validation errors before submitting");
            return;
        }

        try
        {
            var values = this.Form.GetValues();
            var success = await this.OnFormSubmitAsync(values);

            if (success)
            {
                await this._toastContext.ShowSuccessAsync("Form submitted successfully");
                await this.OnFormSubmittedAsync(values);
            }
        }
        catch (Exception ex)
        {
            await this._toastContext.ShowErrorAsync($"Error submitting form: {ex.Message}");
        }
    }

    protected virtual async Task CancelFormAsync()
    {
        var shouldCancel = await this.OnFormCancellingAsync();

        if (shouldCancel)
        {
            await this._navigationContext.NavigateBackAsync();
        }
    }

    protected abstract Task<bool> OnFormSubmitAsync(Dictionary<string, object?> values);

    protected virtual Task OnFormSubmittedAsync(Dictionary<string, object?> values)
    {
        return Task.CompletedTask;
    }

    protected virtual Task<bool> OnFormCancellingAsync()
    {
        return Task.FromResult(true);
    }

    public override void Dispose()
    {
        this.Form.Dispose();
        base.Dispose();
    }
}