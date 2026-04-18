using System.ComponentModel;
using System.Collections.Generic;

namespace work5.Models
{
    public class TransactionHistory
    {
        public BindingList<Transaction> Transactions { get; } = new BindingList<Transaction>();

        public void Add(Transaction tx)
        {
            Transactions.Add(tx);
        }
    }
}
