using Authentication.Pages;
using Authentication.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Conspectre.Abstractions;
using Conspectre.Services;
using Conspectre.Configuration;

var host = Host.CreateDefaultBuilder(args)
               .ConfigureServices(services =>
               {
                   // Configure Conspectre with the new fluent API
                   services.AddConspectre(config =>
                   {
                       config.WithTheme("dark")
                             .WithErrorHandling(ErrorHandlingMode.ShowToast)
                             .WithRenderSettings(render =>
                             {
                                 render.WithRefreshRate(30)
                                       .WithTitle("User Management System")
                                       .WithCursorVisible(false);
                             })
                             .WithInitialPage<LoginPage>();
                   });
        
                   services.AddSingleton<IAuthenticationService, AuthenticationService>();
                   services.AddSingleton<IUserService, UserService>();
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