using FlashCards.Services;
using FlashCards.ViewModels;
using Microsoft.Extensions.Logging;

namespace FlashCards;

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

        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory, "flashcards.db3");

        builder.Services.AddSingleton<ICardRepository>(
            _ => new SqliteCardRepository(databasePath));

        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<CardsViewModel>();
        builder.Services.AddSingleton<QuizViewModel>();

        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<CardsPage>();
        builder.Services.AddSingleton<QuizPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}