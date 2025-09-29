using MauiBankingExercise.ViewModels;

namespace MauiBankingExercise.Views
{
    public partial class TransferPage : ContentPage
    {
        private readonly TransferPageViewModel _viewModel;

        public TransferPage(int accountId)
        {
            InitializeComponent();
            _viewModel = new TransferPageViewModel(accountId);
            BindingContext = _viewModel;
        }
    }
}