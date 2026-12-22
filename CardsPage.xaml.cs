using FlashCards.Models;
using FlashCards.ViewModels;

namespace FlashCards;

public partial class CardsPage : ContentPage
{
    private readonly CardsViewModel _viewModel;

    public CardsPage(CardsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Card card)
        {
            await _viewModel.DeleteCommand.ExecuteAsync(card);
        }
    }
}