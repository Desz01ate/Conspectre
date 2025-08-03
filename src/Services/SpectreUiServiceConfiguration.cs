namespace Conspectre.Services;

using System.Threading.Channels;
using Abstractions;
using Commands;
using Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class SpectreUiServiceConfiguration
{
    public static IServiceCollection AddConspectreUI(this IServiceCollection services)
    {
        // Register channels for navigation and toast commands
        var navigationChannel = Channel.CreateUnbounded<NavigationCommand>();
        var toastChannel = Channel.CreateUnbounded<ToastCommand>();

        services.AddSingleton(navigationChannel.Reader);
        services.AddSingleton(navigationChannel.Writer);
        services.AddSingleton(toastChannel.Reader);
        services.AddSingleton(toastChannel.Writer);

        // Register framework services
        services.AddSingleton<IRenderEngine, ConsoleRenderEngine>();
        services.AddSingleton<IPageFactory, PageFactory>();
        services.AddSingleton<IPageManager, PageManager>();
        services.AddSingleton<IToastManager, ToastManager>();
        services.AddSingleton<IToastContext, ToastContext>();
        services.AddSingleton<INavigationContext, NavigationContext>();
        services.AddSingleton<IInputProcessor, InputProcessor>();
        services.AddSingleton<ILayoutManager, LayoutManager>();

        return services;
    }

    public static IServiceCollection AddConspectre(this IServiceCollection services, Action<ConspectreBuilder> configure)
    {
        var builder = new ConspectreBuilder(services);
        configure(builder);
        var configuration = builder.Build();

        // Register the configuration
        services.AddSingleton(configuration);

        // Register the core services
        services.AddConspectreUI();

        // Register the application host with the configuration
        services.AddSingleton<IApplicationHost>(provider =>
        {
            var navigationReader = provider.GetRequiredService<ChannelReader<NavigationCommand>>();
            var toastReader = provider.GetRequiredService<ChannelReader<ToastCommand>>();
            var renderEngine = provider.GetRequiredService<IRenderEngine>();
            var pageManager = provider.GetRequiredService<IPageManager>();
            var toastManager = provider.GetRequiredService<IToastManager>();
            var inputProcessor = provider.GetRequiredService<IInputProcessor>();
            var layoutManager = provider.GetRequiredService<ILayoutManager>();
            var toastContext = provider.GetRequiredService<IToastContext>();

            return new ApplicationHost(
                navigationReader,
                toastReader,
                renderEngine,
                pageManager,
                toastManager,
                inputProcessor,
                layoutManager,
                toastContext,
                configuration.InitialPageType ?? throw new InvalidOperationException("Initial page type must be specified"),
                configuration.InitialPageArgs);
        });

        return services;
    }

    public static IServiceCollection AddConspectreHost<TInitialPage>(this IServiceCollection services, params object[] initialPageArgs)
        where TInitialPage : class, IPage
    {
        return services.AddConspectre(builder =>
        {
            builder.WithInitialPage<TInitialPage>(initialPageArgs);
        });
    }
}