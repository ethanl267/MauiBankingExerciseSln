using MauiBankingExercise.Models;
using SQLite;
using SQLiteNetExtensions.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace MauiBankingExercise.Services
{
    public class BankingDatabaseService
    {
        private readonly SQLiteConnection _db;

        public BankingDatabaseService(SQLiteConnection db)
        {
            _db = db;

            // Ensure transaction types exist
            SeedTransactionTypes();
        }

        private void SeedTransactionTypes()
        {
            try
            {
                var existing = _db.Table<TransactionType>().ToList();
                if (!existing.Any())
                {
                    // Create transaction types one by one
                    var deposit = new TransactionType { Name = "Deposit" };
                    var withdrawal = new TransactionType { Name = "Withdrawal" };

                    _db.Insert(deposit);
                    _db.Insert(withdrawal);

                    Console.WriteLine("Transaction types seeded successfully");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding transaction types: {ex.Message}");
            }
        }

        public List<Account> GetAllAccounts()
        {
            return _db.Table<Account>().ToList();
        }

        public List<Account> GetAccountsByCustomerId(int id)
        {
            return _db.Table<Account>().Where(x => x.CustomerId == id).ToList();
        }

        public Account GetAccountById(int accountId)
        {
            try
            {
                return _db.GetWithChildren<Account>(accountId);
            }
            catch
            {
                // Fallback to regular get if GetWithChildren fails
                return _db.Table<Account>().Where(a => a.AccountId == accountId).FirstOrDefault();
            }
        }

        public List<Transaction> GetTransactionsByAccountId(int id)
        {
            try
            {
                return _db.GetAllWithChildren<Transaction>()
                         .Where(x => x.AccountId == id)
                         .OrderByDescending(x => x.TransactionDate)
                         .ToList();
            }
            catch
            {
                // Fallback if GetAllWithChildren fails
                var transactions = _db.Table<Transaction>()
                                     .Where(x => x.AccountId == id)
                                     .OrderByDescending(x => x.TransactionDate)
                                     .ToList();

                // Manually load transaction types
                foreach (var transaction in transactions)
                {
                    transaction.TransactionType = _db.Table<TransactionType>()
                                                    .Where(tt => tt.TransactionTypeId == transaction.TransactionTypeId)
                                                    .FirstOrDefault();
                }

                return transactions;
            }
        }

        public List<Customer> GetAllCustomers()
        {
            return _db.Table<Customer>()
                      .Take(2)
                      .ToList();
        }

        public TransactionType GetTransactionTypeByName(string name)
        {
            return _db.Table<TransactionType>().Where(tt => tt.Name == name).FirstOrDefault();
        }

        public bool ProcessTransaction(int accountId, decimal amount, string transactionTypeName, string description = "")
        {
            try
            {
                var account = GetAccountById(accountId);
                if (account == null) return false;

                var transactionType = GetTransactionTypeByName(transactionTypeName);
                if (transactionType == null) return false;

                // Check for sufficient funds for withdrawal
                if (transactionTypeName == "Withdrawal" && account.AccountBalance < amount)
                    return false;

                // Update account balance
                if (transactionTypeName == "Deposit")
                    account.AccountBalance += amount;
                else if (transactionTypeName == "Withdrawal")
                    account.AccountBalance -= amount;

                // Save updated account
                _db.Update(account);

                // Create transaction record
                var transaction = new Transaction
                {
                    AccountId = accountId,
                    TransactionTypeId = transactionType.TransactionTypeId,
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    Description = description ?? string.Empty
                };

                _db.Insert(transaction);
                return true;
            }
            catch (Exception ex)
            {
                // Log error if needed
                System.Diagnostics.Debug.WriteLine($"Transaction failed: {ex.Message}");
                return false;
            }
        }

        public bool DepositMoney(int accountId, decimal amount, string description = "")
        {
            return ProcessTransaction(accountId, amount, "Deposit", description);
        }

        public bool WithdrawMoney(int accountId, decimal amount, string description = "")
        {
            return ProcessTransaction(accountId, amount, "Withdrawal", description);
        }
    }
}


