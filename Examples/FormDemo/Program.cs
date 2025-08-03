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
        // Configure form for responsive layout with comfortable spacing and padding
        form.WithDefaultWidth(FormControlWidth.Fill)
            .WithLayout(1, 1)
            // Add a custom welcome message using IRenderable
            .AddRenderable(new Markup("[bold yellow]Welcome to User Registration![/]"), "welcome-header")
            .AddRenderable(new Text("Please fill out the form below to create your account."))
            .AddTextBox("firstName", "First Name", textBox =>
            {
                textBox.WithValidator(value => !string.IsNullOrWhiteSpace(value))
                       .WithPlaceholder("Enter your first name")
                       .WithWidth(FormControlWidth.Fill);
            })
            .AddTextBox("lastName", "Last Name", textBox =>
            {
                textBox.WithValidator(value => !string.IsNullOrWhiteSpace(value))
                       .WithPlaceholder("Enter your last name")
                       .WithWidth(FormControlWidth.Fill);
            })
            .AddTextBox("email", "Email Address", textBox =>
            {
                textBox.WithValidator(value => value.Contains('@') && value.Contains('.'))
                       .WithPlaceholder("user@example.com")
                       .WithWidth(FormControlWidth.Fill);
            })
            // Add a custom password strength indicator
            .AddRenderable(new Markup("[dim]Password Requirements: At least 6 characters[/]"))
            .AddTextBox("password", "Password", textBox =>
            {
                textBox.AsPassword()
                       .WithValidator(value => value.Length >= 6)
                       .WithPlaceholder("Minimum 6 characters")
                       .WithFixedWidth(30) // Fixed width for password field
                       .WithFixedHeight(3); // Multi-line height for demonstration
            })
            .AddSeparator("Account Settings")
            .AddComboBox<string>("role", "Role", comboBox =>
            {
                comboBox.AddItem("User", "Regular User")
                        .AddItem("Admin", "Administrator")
                        .AddItem("Guest", "Guest User")
                        .WithPlaceholder("Select a role")
                        .WithWidth(FormControlWidth.Auto); // Auto-size based on content
            })
            .AddCheckBox("agreeToTerms", "I agree to the terms and conditions", checkBox =>
            {
                checkBox.WithCheckedText("[X]")
                        .WithUncheckedText("[ ]")
                        .WithWidth(FormControlWidth.Auto);
            })
            .AddCheckBox("newsletter", "Subscribe to newsletter", checkBox =>
            {
                checkBox.WithWidth(FormControlWidth.Auto);
            })
            // Add a sample table
            .AddSeparator("Sample Table")
            .AddTable<ProjectInfo>("projects", "Recent Projects", table =>
            {
                table.AddColumn("Name", "Name")
                     .AddColumn("Path", "Path", col => col.WithFormatter(item =>
                     {
                         var project = (ProjectInfo)item;
                         return project.Path.Replace(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "~");
                     }))
                     .AddColumn("Sessions", "SessionCount", col => col.WithFormatter(item =>
                     {
                         var project = (ProjectInfo)item;
                         return $"[dim]{project.SessionCount}[/]";
                     }))
                     .WithData(GetSampleProjects())
                     .WithPageSize(5)
                     .WithExpanded(true)
                     .WithSelectedRowColor(Color.Yellow)
                     .WithNormalRowColor(Color.Grey)
                     .WithKeyBindings(kb =>
                     {
                         // Override default arrow key behavior - use WASD keys instead
                         kb.BindSync("move_up", ConsoleKey.W, t => { t.MoveSelectionUp(); return true; }, description: "Move up with W")
                           .BindSync("move_down", ConsoleKey.S, t => { t.MoveSelectionDown(); return true; }, description: "Move down with S")
                           .BindSync("previous_page", ConsoleKey.A, t => { t.PreviousPage(); return true; }, description: "Previous page with A")
                           .BindSync("next_page", ConsoleKey.D, t => { t.NextPage(); return true; }, description: "Next page with D")
                           // Add Vim-style navigation as additional keys
                           .BindSync("vim_up", ConsoleKey.K, t => { t.MoveSelectionUp(); return true; }, description: "Move up (Vim style)")
                           .BindSync("vim_down", ConsoleKey.J, t => { t.MoveSelectionDown(); return true; }, description: "Move down (Vim style)")
                           .BindSync("vim_left", ConsoleKey.H, t => { t.PreviousPage(); return true; }, description: "Previous page (Vim style)")
                           .BindSync("vim_right", ConsoleKey.L, t => { t.NextPage(); return true; }, description: "Next page (Vim style)")
                           // Add a custom key for quick jump to middle
                           .BindSync("jump_middle", ConsoleKey.M, t => 
                           {
                               t.SelectItem(t.Data.Count / 2);
                               return true;
                           }, description: "Jump to middle item");
                     });
            })
            // Add a footer with submission instructions
            .AddRenderable(new Markup("[dim]Press Enter to submit or Tab to navigate between fields[/]"));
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

    private static List<ProjectInfo> GetSampleProjects()
    {
        return new List<ProjectInfo>
        {
            new ProjectInfo { Name = "Conspectre", Path = "/home/user/Projects/Conspectre", SessionCount = 15 },
            new ProjectInfo { Name = "MyWebApp", Path = "/home/user/Projects/MyWebApp", SessionCount = 8 },
            new ProjectInfo { Name = "DataProcessor", Path = "/home/user/Projects/DataProcessor", SessionCount = 23 },
            new ProjectInfo { Name = "APIService", Path = "/home/user/Projects/APIService", SessionCount = 12 },
            new ProjectInfo { Name = "MobileApp", Path = "/home/user/Projects/MobileApp", SessionCount = 6 },
            new ProjectInfo { Name = "DocumentGenerator", Path = "/home/user/Projects/DocumentGenerator", SessionCount = 4 },
            new ProjectInfo { Name = "TestFramework", Path = "/home/user/Projects/TestFramework", SessionCount = 19 }
        };
    }
}

public class ProjectInfo
{
    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public int SessionCount { get; set; }
}