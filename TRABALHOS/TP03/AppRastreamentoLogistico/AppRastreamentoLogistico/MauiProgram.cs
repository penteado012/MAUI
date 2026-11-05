using Microsoft.Extensions.Logging;

// Trabalho Prático 03 - Rastreamento Logístico
// Dupla: Matheus Penteado de Barros Pantojo CB3031501 e João Victor Gomes sinopoli Cb3032094

namespace AppRastreamentoLogistico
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
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
