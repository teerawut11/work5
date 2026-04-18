using System;

namespace work5.Models
{
    public class FixedAccount : Account
    {
        private int _withdrawCountThisMonth;
        public int WithdrawCountThisMonth => _withdrawCountThisMonth;
        public int MaxFreeWithdrawals { get; } = 2;
        public decimal ExtraFee { get; } = 10m;

        public FixedAccount(string accountNumber, decimal initialBalance = 0m)
            : base(accountNumber, initialBalance)
        {
            _withdrawCountThisMonth = 0;
        }

        public override bool Withdraw(decimal amount, out decimal feeApplied)
        {
            feeApplied = 0m;
            if (amount <= 0) return false;
            _withdrawCountThisMonth++;
            if (_withdrawCountThisMonth > MaxFreeWithdrawals)
            {
                feeApplied = ExtraFee;
            }

            var total = amount + feeApplied;
            if (Balance - total < 0) return false;
            Balance -= total;
            return true;
        }
    }
}
