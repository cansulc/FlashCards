using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlashCards.Models;
using FlashCards.Services;
using SQLite;

namespace FlashCards.ViewModels;

public partial class CardsViewModel : ObservableObject
{
    private readonly ICardRepository _repository;

    public ObservableCollection<Card> Cards { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string _question = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    private string _answer = "";

    [ObservableProperty] private string _message = "";

    public CardsViewModel(ICardRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var all = await _repository.GetAllAsync();

            Cards.Clear();
            foreach (var card in all)
                Cards.Add(card);

            Message = $"{Cards.Count} cards";
        }
        catch (SQLiteException)
        {
            Message = "Could not open your cards. Please restart the app.";
        }
    }

    private bool CanAdd()
    {
        return !string.IsNullOrWhiteSpace(Question)
            && !string.IsNullOrWhiteSpace(Answer);
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        try
        {
            var card = new Card
            {
                Question = Question.Trim(),
                Answer = Answer.Trim()
            };
            await _repository.SaveAsync(card);

            Question = "";
            Answer = "";
            await LoadAsync();
        }
        catch (SQLiteException)
        {
            Message = "Could not save the card. Please try again.";
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(Card card)
    {
        try
        {
            await _repository.DeleteAsync(card);
            await LoadAsync();
        }
        catch (SQLiteException)
        {
            Message = "Could not delete the card. Please try again.";
        }
    }
}