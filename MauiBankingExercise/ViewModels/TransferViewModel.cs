using MauiBankingExercise.Models;
using MauiBankingExercise.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiBankingExercise.ViewModels
{
    public class TransferPageViewModel : INotifyPropertyChanged
    {
        private readonly BankingDatabaseService _databaseService;
        private readonly int _accountId;
        private Account _currentAccount;
        private decimal _transactionAmount;
        private string _description;

        public ObservableCollection<Transaction> Transactions { get; set; }

        public Account CurrentAccount
        {
            get => _currentAccount;
            set
            {
                _currentAccount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(AccountBalance));
                OnPropertyChanged(nameof(AccountNumber));
            }
        }

        public decimal AccountBalance => CurrentAccount?.AccountBalance ?? 0;
        public string AccountNumber => CurrentAccount?.AccountNumber ?? "";

        public decimal TransactionAmount
        {
            get => _transactionAmount;
            set
            {
                _transactionAmount = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public ICommand DepositCommand { get; }
        public ICommand WithdrawCommand { get; }

        public TransferPageViewModel(int accountId)
        {
            _accountId = accountId;
            _databaseService = new BankingDatabaseService(App.DbConnection);
            Transactions = new ObservableCollection<Transaction>();

            DepositCommand = new Command(async () => await ProcessDeposit());
            WithdrawCommand = new Command(async () => await ProcessWithdrawal());

            LoadAccountData();
        }

        public void LoadAccountData()
        {
            CurrentAccount = _databaseService.GetAccountById(_accountId);
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            if (CurrentAccount == null) return;

            var transactions = _databaseService.GetTransactionsByAccountId(CurrentAccount.AccountId);
            Transactions.Clear();
            foreach (var transaction in transactions)
            {
                Transactions.Add(transaction);
            }
        }

        private async Task ProcessDeposit()
        {
            if (TransactionAmount <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid amount", "OK");
                return;
            }

            try
            {
                var success = _databaseService.DepositMoney(_accountId, TransactionAmount, Description);

                if (success)
                {
                    LoadAccountData(); // Refresh data
                    var depositAmount = TransactionAmount; // Store amount before clearing
                    TransactionAmount = 0;
                    Description = string.Empty;
                    await Application.Current.MainPage.DisplayAlert("Success", $"R{depositAmount:F2} deposited successfully", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Deposit failed", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Deposit failed: {ex.Message}", "OK");
            }
        }

        private async Task ProcessWithdrawal()
        {
            if (TransactionAmount <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid amount", "OK");
                return;
            }

            if (TransactionAmount > CurrentAccount.AccountBalance)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Insufficient funds", "OK");
                return;
            }

            try
            {
                var success = _databaseService.WithdrawMoney(_accountId, TransactionAmount, Description);

                if (success)
                {
                    LoadAccountData(); // Refresh data
                    var withdrawAmount = TransactionAmount; // Store amount before clearing
                    TransactionAmount = 0;
                    Description = string.Empty;
                    await Application.Current.MainPage.DisplayAlert("Success", $"R{withdrawAmount:F2} withdrawn successfully", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Withdrawal failed", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Withdrawal failed: {ex.Message}", "OK");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}