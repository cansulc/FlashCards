using FlashCards.ViewModels;

namespace FlashCards;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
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

    private async void OnCardsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cards");
    }

    private async void OnQuizClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//quiz");
    }
}