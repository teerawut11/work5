using System;

namespace work5.Models
{
    public class SavingAccount : Account
    {
        public SavingAccount(string accountNumber, decimal initialBalance = 0m)
            : base(accountNumber, initialBalance)
        {
        }

        public override bool Withdraw(decimal amount, out decimal feeApplied)
        {
            feeApplied = 0m;
            if (amount <= 0) return false;
            if (Balance - amount < 0) return false; // cannot go negative
            Balance -= amount;
            return true;
        }
    }
}
