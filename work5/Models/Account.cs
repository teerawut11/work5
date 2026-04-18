using System;

namespace work5.Models
{
    public abstract class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        protected Account(string accountNumber, decimal initialBalance = 0m)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
            Balance += amount;
        }

        public abstract bool Withdraw(decimal amount, out decimal feeApplied);
    }
}
