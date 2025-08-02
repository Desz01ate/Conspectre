using Authentication.Pages;
using Authentication.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Conspectre.Abstractions;
using Conspectre.Services;

var host = Host.CreateDefaultBuilder(args)
               .ConfigureServices(services =>
               {
                   services.AddConspectreHost<LoginPage>();
        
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