using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;

namespace BotaSamuelLab7
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureEssentials(essentials =>
                {
#if WINDOWS
                    // Configure Bing Maps API Key for Windows
                    // Get your free API key from: https://www.bingmapsportal.com/
                    essentials.UseMapServiceToken("YOUR_BING_MAPS_API_KEY_HERE");
#endif
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}


