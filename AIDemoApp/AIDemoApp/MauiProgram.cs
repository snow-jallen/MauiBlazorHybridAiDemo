using Microsoft.Extensions.Logging;
using AIDemoApp.Shared.Services;
using AIDemoApp.Services;

namespace AIDemoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Add device-specific services used by the AIDemoApp.Shared project
        builder.Services.AddSingleton<IFormFactor, FormFactor>();

        builder.Services.AddHttpClient("aidemoapp-web", client =>
        {            
            client.BaseAddress = new Uri("https://localhost:7252");
        });

        builder.Services.AddTransient<IJokeAssistant, MauiJokeClient>();
        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
