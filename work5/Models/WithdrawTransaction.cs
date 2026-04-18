using System;

namespace work5.Models
{
    public class WithdrawTransaction : ITransaction
    {
        private readonly Account _account;
        private readonly TransactionHistory _history;

        public WithdrawTransaction(Account account, TransactionHistory history)
        {
            _account = account;
            _history = history;
        }

        public void Execute(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
            if (!_account.Withdraw(amount, out decimal fee))
            {
                throw new InvalidOperationException("Withdraw failed (insufficient funds or invalid amount)");
            }

            var tx = new Transaction
            {
                Time = DateTime.Now,
                AccountNumber = _account.AccountNumber,
                Type = "Withdraw",
                Amount = amount,
                Fee = fee,
                BalanceAfter = _account.Balance
            };
            _history.Add(tx);
        }
    }
}
