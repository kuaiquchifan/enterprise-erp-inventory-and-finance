using Microsoft.Extensions.DependencyInjection;
using myclient.Navigation;
using myclient.Services;
using myclient.Views;

namespace myclient;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();

        services.AddSingleton(
            new HttpClient
            {
                BaseAddress =
                    new Uri("http://127.0.0.1:8000/"),
                Timeout = TimeSpan.FromSeconds(15)
            });

        services.AddSingleton<IAppRouter, AppRouter>();
        services.AddSingleton<IHomeService, HomeService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IAppSession, AppSession>();
        services.AddTransient<LoginPage>();
        services.AddTransient<RegisterPage>();
        services.AddTransient<UserDashboardPage>();
        services.AddSingleton<MainForm>();
        services.AddTransient<HomePage>();

        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });

        Application.Run(provider.GetRequiredService<MainForm>());
    }
}