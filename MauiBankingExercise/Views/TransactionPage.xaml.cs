namespace MauiBankingExercise.Views;
using MauiBankingExercise.Services;
using MauiBankingExercise.ViewModels;
using MauiBankingExercise.Models;

public partial class TransactionPage : ContentPage
{
    private readonly TransactionViewModel _viewModel;

    public TransactionPage(int AccountId)
    {
        InitializeComponent();
        _viewModel = new TransactionViewModel(AccountId);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Refresh the transaction list when returning from TransferPage
        // This ensures that new transactions made on TransferPage show up here
        if (_viewModel != null)
        {
            await _viewModel.LoadTransactionsAsync();
        }
    }
}