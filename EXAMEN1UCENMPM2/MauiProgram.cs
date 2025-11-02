using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using EXAMEN1UCENMPM2.Converters;


namespace EXAMEN1UCENMPM2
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
            });


            // Registrar convertidor si lo prefieres por DI
            builder.Services.AddSingleton<Base64ToImageConverter>();


            return builder.Build();
        }
    }
}
