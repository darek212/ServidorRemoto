using Microsoft.Extensions.Logging;
using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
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
                    fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
                    fonts.AddFont("Roboto-Regular.ttf", "RobotoRegular");
                    fonts.AddFont("Montserrat-Regular.ttf", "MontserratRegular");
                });

            builder.Services.AddSingleton<Login>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<DataBaseService>(provider =>
            {
                string path = Path.Combine(FileSystem.AppDataDirectory, "game.db3");
                return new DataBaseService(path);
            });

            return builder.Build();
        }
    }
}
