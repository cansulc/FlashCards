using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlashCards.Services;
using SQLite;

namespace FlashCards.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly ICardRepository _repository;

    [ObservableProperty] private string _summary = "";
    [ObservableProperty] private double _progress;

    public HomeViewModel(ICardRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var cards = await _repository.GetAllAsync();
            int learned = cards.Count(c => c.IsLearned);

            Summary = $"You learned {learned} of {cards.Count} cards";

            Progress = cards.Count == 0 ? 0 : (double)learned / cards.Count;
        }
        catch (SQLiteException)
        {
            Summary = "Could not open your cards. Please restart the app.";
        }
    }
}