using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlashCards.Models;
using FlashCards.Services;
using SQLite;

namespace FlashCards.ViewModels;

public partial class QuizViewModel : ObservableObject
{
    private readonly ICardRepository _repository;
    private List<Card> _cards = [];
    private int _index;
    private int _score;

    [ObservableProperty] private string _question = "";
    [ObservableProperty] private string _message = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckCommand))]
    private string _userAnswer = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckCommand))]
    private bool _isWaiting;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private bool _isChecked;

    public QuizViewModel(ICardRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        try
        {
            var all = await _repository.GetAllAsync();

            _cards = all.OrderBy(c => Random.Shared.Next()).ToList();
            _index = 0;
            _score = 0;
            ShowQuestion();
        }
        catch (SQLiteException)
        {
            Message = "Could not open your cards. Please restart the app.";
        }
    }

    private void ShowQuestion()
    {
        UserAnswer = "";
        IsChecked = false;

        if (_cards.Count == 0)
        {
            Question = "No cards yet";
            Message = "Add some cards on the My Cards page first.";
            IsWaiting = false;
        }
        else if (_index == _cards.Count)
        {
            Question = "Finished!";
            Message = $"Your score: {_score} / {_cards.Count}";
            IsWaiting = false;
        }
        else
        {
            Question = _cards[_index].Question;
            Message = $"Card {_index + 1} of {_cards.Count}";
            IsWaiting = true;
        }
    }

    private bool CanCheck()
    {
        return IsWaiting && !string.IsNullOrWhiteSpace(UserAnswer);
    }

    [RelayCommand(CanExecute = nameof(CanCheck))]
    private async Task CheckAsync()
    {
        var card = _cards[_index];
        IsWaiting = false;
        IsChecked = true;

        if (card.IsCorrect(UserAnswer))
        {
            _score++;
            card.IsLearned = true;
            Message = "Correct!";
        }
        else
        {
            card.IsLearned = false;
            Message = $"Not quite. The answer is: {card.Answer}";
        }

        try
        {
            await _repository.SaveAsync(card);
        }
        catch (SQLiteException)
        {
            Message = "Could not save your progress.";
        }
    }

    [RelayCommand(CanExecute = nameof(IsChecked))]
    private void Next()
    {
        _index++;
        ShowQuestion();
    }
}