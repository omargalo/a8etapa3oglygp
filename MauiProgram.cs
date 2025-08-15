using Microsoft.Extensions.Logging;
using A8Etapa3OGLYGP.Services;
using A8Etapa3OGLYGP.ViewModels;

namespace A8Etapa3OGLYGP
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

            // DI: servicios y página principal
            builder.Services.AddSingleton(new HttpClient());
            builder.Services.AddSingleton<ApiClient>();
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}
