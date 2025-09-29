using Microsoft.Extensions.Logging;
using SmartHouse.Services;
using SmartHouse.Views;
using SmartHouse.ViewModels;

namespace SmartHouse
{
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            // Registrar servicios
            builder.Services.AddSingleton<SupabaseService>(SupabaseService.Instance);
            
            // Registrar ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<CreateLightViewModel>();
            builder.Services.AddTransient<ManageLightsViewModel>();
            builder.Services.AddTransient<LightEventsViewModel>();
            
            // Registrar Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<CreateLightPage>();
            builder.Services.AddTransient<ManageLightsPage>();
            builder.Services.AddTransient<LightEventsPage>();

            return builder.Build();
        }
    }
}