using Blazor.Sonner.Extensions;
using Dayly.Data;
using Dayly.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
namespace Dayly
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()

        {
            QuestPDF.Settings.License = LicenseType.Community;
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddDbContext<AppDbContext>();
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddSonner();
            builder.Services.AddScoped<IJournalService, JournalService>();
            builder.Services.AddScoped<IMoodService, MoodService>();
            builder.Services.AddScoped<ITagService, TagService>();
            builder.Services.AddScoped<ThemeService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

#endif
            var app = builder.Build();
            using(var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Database.EnsureCreated();

    
            }
            return app;
        }
    }
}
