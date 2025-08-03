using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Conspectre.Abstractions;
using Conspectre.Services;
using Conspectre.Configuration;
using Conspectre.Pages;
using Conspectre.Components;
using Spectre.Console;
using Spectre.Console.Rendering;

var host = Host.CreateDefaultBuilder(args)
               .ConfigureServices(services =>
               {
                   services.AddConspectre(config =>
                   {
                       config.WithTheme(ConspectreThemes.Dark)
                             .WithErrorHandling(ErrorHandlingMode.ShowToast)
                             .WithRenderSettings(render =>
                             {
                                 render.WithRefreshRate(30)
                                       .WithTitle("Form Demo Application")
                                       .WithCursorVisible(false);
                             })
                             .WithInitialPage<UserRegistrationPage>();
                   });
               })
               .Build();

var app = host.Services.GetRequiredService<IApplicationHost>();

try
{
    await app.RunAsync();
}
finally
{
    app.Dispose();
}

public class UserRegistrationPage : FormPage
{
    public override string Title => "User Registration Form";

    public UserRegistrationPage(INavigationContext navigationContext, IToastContext toastContext)
        : base(navigationContext, toastContext, "User Registration")
    {
    }

    protected override void ConfigureForm(Form form)
    {
        form.AddTextBox("firstName", "First Name", textBox =>
            {
                textBox.WithValidator(value => !string.IsNullOrWhiteSpace(value))
                       .WithPlaceholder("Enter your first name");
            })
            .AddTextBox("lastName", "Last Name", textBox =>
            {
                textBox.WithValidator(value => !string.IsNullOrWhiteSpace(value))
                       .WithPlaceholder("Enter your last name");
            })
            .AddTextBox("email", "Email Address", textBox =>
            {
                textBox.WithValidator(value => value.Contains("@") && value.Contains("."))
                       .WithPlaceholder("user@example.com");
            })
            .AddTextBox("password", "Password", textBox =>
            {
                textBox.AsPassword()
                       .WithValidator(value => value.Length >= 6)
                       .WithPlaceholder("Minimum 6 characters");
            })
            .AddComboBox<string>("role", "Role", comboBox =>
            {
                comboBox.AddItem("User", "Regular User")
                        .AddItem("Admin", "Administrator")
                        .AddItem("Guest", "Guest User")
                        .WithPlaceholder("Select a role");
            })
            .AddCheckBox("agreeToTerms", "I agree to the terms and conditions", checkBox =>
            {
                checkBox.WithCheckedText("[X]")
                        .WithUncheckedText("[ ]");
            })
            .AddCheckBox("newsletter", "Subscribe to newsletter");
    }

    protected override ValueTask<IRenderable?> RenderAdditionalContentAsync()
    {
        var info = new Panel(new Markup("""
                                        [yellow]Form Demo Instructions:[/]
                                        • Use [green]TAB[/] or [green]↑↓[/] to navigate between fields
                                        • Press [green]SPACE[/] or [green]ENTER[/] to toggle checkboxes  
                                        • Press [green]SPACE[/] or [green]ENTER[/] to open combo box dropdown
                                        • Use [green]↑↓[/] to navigate dropdown, [green]ENTER[/] to select
                                        • Press [green]F2[/] to submit the form
                                        • Press [green]F5[/] to reset the form
                                        """))
                   .Header("Help")
                   .BorderColor(Color.Yellow);

        return ValueTask.FromResult<IRenderable?>(info);
    }

    protected override async Task<bool> OnFormSubmitAsync(Dictionary<string, object?> values)
    {
        var agreeToTerms = this.Form.GetValue<bool>("agreeToTerms");

        if (!agreeToTerms)
        {
            return false;
        }

        // Simulate processing delay
        await Task.Delay(1000);

        // Log the form data (in a real app, you'd save to database)
        Console.WriteLine("User Registration Data:");

        foreach (var (key, value) in values)
        {
            Console.WriteLine($"  {key}: {value}");
        }

        return true;
    }

    protected override async Task OnFormSubmittedAsync(Dictionary<string, object?> values)
    {
        var firstName = this.Form.GetValue<string>("firstName");

        // Navigate to a success page or back to previous page
        await Task.Delay(2000);

        // In a real app, you might navigate to a welcome page
        // For this demo, we'll just show the result in console
        Console.WriteLine($"Welcome, {firstName}! Registration completed successfully.");
    }
}