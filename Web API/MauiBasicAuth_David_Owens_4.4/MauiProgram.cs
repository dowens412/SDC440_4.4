using MauiBasicAuth_David_Owens_4_4.Services;
using MauiBasicAuth_David_Owens_4_4.ViewModels;
using MauiBasicAuth_David_Owens_4_4.Views;

namespace MauiBasicAuth_David_Owens_4_4;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        // Services
        builder.Services.AddSingleton<ApiService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DataEntryViewModel>();

        // Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DataEntryPage>();

        return builder.Build();
    }
}