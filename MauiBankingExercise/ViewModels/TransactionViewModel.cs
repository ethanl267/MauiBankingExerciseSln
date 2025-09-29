using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using MauiBankingExercise.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiBankingExercise.ViewModels
{
    public class TransactionViewModel : INotifyPropertyChanged
    {
        private readonly BankingDatabaseService _databaseService;
        private readonly int _accountId;

        private Account _selectedAccount;
        public Account SelectedAccount
        {
            get => _selectedAccount;
            set
            {
                _selectedAccount = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Transaction> Transactions { get; } = new();
        public ICommand NavigateToTransferCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public TransactionViewModel(int accountId)
        {
            _accountId = accountId;
            _databaseService = new BankingDatabaseService(App.DbConnection);

            NavigateToTransferCommand = new Command(async () => await NavigateToTransferAsync());

            // Load data immediately
            LoadTransactionsAsync();
        }

        public async Task LoadTransactionsAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    // Load account details
                    SelectedAccount = _databaseService.GetAccountById(_accountId);

                    // Load transactions for this account
                    var transactions = _databaseService.GetTransactionsByAccountId(_accountId);

                    // Update UI on main thread
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        Transactions.Clear();
                        foreach (var transaction in transactions)
                        {
                            Transactions.Add(transaction);
                        }
                    });
                });

                Console.WriteLine($"Loaded {Transactions.Count} transactions for account {_accountId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading transactions: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to load transactions", "OK");
            }
        }

        private async Task NavigateToTransferAsync()
        {
            try
            {
                if (Application.Current?.MainPage?.Navigation != null)
                {
                    await Application.Current.MainPage.Navigation.PushAsync(new TransferPage(_accountId));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Navigation error: {ex.Message}");
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Error",
                        $"Failed to navigate to transfer page: {ex.Message}", "OK");
                }
            }
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

