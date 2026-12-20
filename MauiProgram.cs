using Microsoft.Extensions.Logging;
using AndroneLarisaLab7_2.Data;

namespace AndroneLarisaLab7_2;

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
        //asta e nou
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(Constants.BaseAddress)
        });
        builder.Services.AddSingleton<IShopListService, RestShopListService>();
        //pana aici
        builder.Services.AddSingleton<ListEntryPage>();
        builder.Services.AddTransient<ListPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}