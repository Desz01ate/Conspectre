# Conspectre

A lightweight, extensible UI framework built on top of [Spectre.Console](https://spectreconsole.net/) for creating rich terminal-based applications with page navigation, input handling, and toast notifications.

## Features

- **Page-based Navigation**: Stack-based navigation system with support for complex page hierarchies
- **Rich Terminal UI**: Built on Spectre.Console for beautiful console rendering
- **Input Management**: Flexible input handling with global and page-specific handlers
- **Toast Notifications**: Built-in toast notification system with different types (Info, Success, Warning, Error)
- **Dependency Injection**: Full integration with Microsoft.Extensions.DependencyInjection
- **Async/Await Support**: Modern async patterns throughout the framework
- **Extensible Architecture**: Clean abstractions allow easy customization and testing

## Quick Start

### 1. Install Dependencies

Add the required NuGet packages to your project:

```xml
<PackageReference Include="Spectre.Console" Version="0.50.1-preview.0.22"/>
<PackageReference Include="Concur" Version="1.4.0-beta-002"/>
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.0"/>
<PackageReference Include="Microsoft.Extensions.Hosting" Version="9.0.0"/>
```

### 2. Create Your First Page

```csharp
using Conspectre.Pages;
using Conspectre.Abstractions;
using Spectre.Console;
using Spectre.Console.Rendering;

public class HomePage : BasePage
{
    private readonly INavigationContext _navigationContext;
    private readonly IToastContext _toastContext;

    public override string Title => "Home Page";

    public HomePage(INavigationContext navigationContext, IToastContext toastContext)
    {
        _navigationContext = navigationContext;
        _toastContext = toastContext;
    }

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        var content = new Panel(new Markup("""
            [green]Welcome to your Conspectre application![/]
            
            Press [yellow]SPACE[/] to show a toast notification
            Press [yellow]ESC[/] to go back
            Press [yellow]Ctrl+Q[/] to quit
            """))
            .Header("Welcome")
            .BorderColor(Color.Blue);

        return ValueTask.FromResult<IRenderable>(content);
    }

    public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
    {
        switch (keyInfo.Key)
        {
            case ConsoleKey.Spacebar:
                await _toastContext.ShowSuccessAsync("Hello from Conspectre!");
                return true;

            default:
                return await base.HandleInputAsync(keyInfo, cancellationToken);
        }
    }
}
```

### 3. Set Up Your Application

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Conspectre.Abstractions;
using Conspectre.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        // Register Conspectre with HomePage as the initial page
        services.AddConspectreHost<HomePage>();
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
```

## Core Concepts

### Pages

Pages are the fundamental building blocks of a Conspectre application. Each page implements the `IPage` interface:

```csharp
public interface IPage : IDisposable
{
    string Title { get; }
    ValueTask<IRenderable> RenderHeaderAsync();
    ValueTask<IRenderable> RenderBodyAsync();
    ValueTask<IRenderable> RenderFooterAsync();
    ValueTask InitializeAsync(CancellationToken cancellationToken = default);
}
```

For convenience, you can inherit from `BasePage` which provides default implementations:

```csharp
public class MyPage : BasePage
{
    public override string Title => "My Custom Page";

    public override ValueTask<IRenderable> RenderBodyAsync()
    {
        return ValueTask.FromResult<IRenderable>(new Markup("Hello World!"));
    }
}
```

### Navigation

Navigate between pages using the `INavigationContext`:

```csharp
// Navigate to a new page
await _navigationContext.NavigateToAsync<TargetPage>();

// Navigate with parameters
await _navigationContext.NavigateToAsync<TargetPage>(param1, param2);

// Navigate back
await _navigationContext.NavigateBackAsync();

// Exit the application
await _navigationContext.ExitAsync();
```

### Input Handling

Handle user input by implementing `IInputHandler` or extending `BasePage`:

```csharp
public override async Task<bool> HandleInputAsync(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken = default)
{
    switch (keyInfo.Key)
    {
        case ConsoleKey.Enter:
            await DoSomething();
            return true; // Input was handled

        default:
            return await base.HandleInputAsync(keyInfo, cancellationToken); // Let base class handle it
    }
}
```

### Toast Notifications

Show toast notifications using `IToastContext`:

```csharp
await _toastContext.ShowInfoAsync("Information message");
await _toastContext.ShowSuccessAsync("Success message");
await _toastContext.ShowWarningAsync("Warning message");
await _toastContext.ShowErrorAsync("Error message");
await _toastContext.ClearAsync(); // Clear current toast
```

### Full Console Control

For pages that need complete control over the console (like games or complex UIs), implement `IFullConsoleControlPage`:

```csharp
public class GamePage : IFullConsoleControlPage
{
    public string Title => "Game";

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // Take full control of the console
        while (!cancellationToken.IsCancellationRequested)
        {
            // Your custom rendering and input logic here
            await Task.Delay(16); // ~60 FPS
        }
    }

    // Other IPage methods...
}
```

## Architecture

Conspectre follows a clean architecture with clear separation of concerns:

- **Abstractions**: Core interfaces defining the framework contracts
- **Services**: Concrete implementations of framework services
- **Commands**: Command objects for navigation and toast operations
- **Pages**: Base page implementations for common scenarios

### Key Services

- `ApplicationHost`: Main orchestrator managing the render loop and navigation
- `PageManager`: Manages the page stack and navigation
- `RenderEngine`: Handles console rendering using Spectre.Console
- `InputProcessor`: Processes user input and routes to appropriate handlers
- `ToastManager`: Manages toast notification display and lifecycle
- `LayoutManager`: Creates and manages the overall page layout

### Dependency Injection

All services are registered with the DI container and can be injected into your pages:

```csharp
public class MyPage : BasePage
{
    public MyPage(INavigationContext navigation, IToastContext toast, IMyCustomService service)
    {
        // Services are automatically injected
    }
}
```

## Global Input Handlers

Register global input handlers that work across all pages:

```csharp
var inputProcessor = serviceProvider.GetRequiredService<IInputProcessor>();

await inputProcessor.RegisterGlobalHandlerAsync(async keyInfo =>
{
    if (keyInfo.Key == ConsoleKey.F1)
    {
        await ShowHelp();
        return true; // Input handled
    }
    return false; // Let other handlers process
});
```

## Built-in Key Bindings

Conspectre includes these built-in global key bindings:

- `ESC` or `B` - Navigate back
- `Ctrl+Q` - Exit application

## Thread Safety

Conspectre is designed to be thread-safe. All navigation and toast operations use channels for safe cross-thread communication.

## Performance

The framework is optimized for performance:

- Page metadata is cached for fast instantiation
- Render loops use efficient async patterns
- Toast notifications are processed asynchronously
- Layout updates are batched for smooth rendering