using System;

namespace work5.Models
{
    public class DepositTransaction : ITransaction
    {
        private readonly Account _account;
        private readonly TransactionHistory _history;

        public DepositTransaction(Account account, TransactionHistory history)
        {
            _account = account;
            _history = history;
        }

        public void Execute(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
            _account.Deposit(amount);
            var tx = new Transaction
            {
                Time = DateTime.Now,
                AccountNumber = _account.AccountNumber,
                Type = "Deposit",
                Amount = amount,
                Fee = 0m,
                BalanceAfter = _account.Balance
            };
            _history.Add(tx);
        }
    }
}
