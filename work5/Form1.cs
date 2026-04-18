using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using work5.Models;

namespace work5
{
    public partial class Form1 : Form
    {
        private readonly List<Account> _accounts = new List<Account>();
        private readonly TransactionHistory _history = new TransactionHistory();

        public Form1()
        {
            InitializeComponent();
            dgvHistory.DataSource = _history.Transactions;

            // seed sample accounts
            _accounts.Add(new SavingAccount("S-1001", 1000m));
            _accounts.Add(new FixedAccount("F-2001", 5000m));

            RefreshAccountsList();
        }

        private void RefreshAccountsList()
        {
            lvAccounts.Items.Clear();
            foreach (var acc in _accounts)
            {
                var type = acc.GetType().Name.Replace("Account", "");
                var item = new ListViewItem(new[] { acc.AccountNumber, type, acc.Balance.ToString("C") });
                item.Tag = acc;
                lvAccounts.Items.Add(item);
            }
        }

        private void btnAddSaving_Click(object sender, EventArgs e)
        {
            var number = "S-" + new Random().Next(1000, 9999);
            _accounts.Add(new SavingAccount(number, 0m));
            RefreshAccountsList();
        }

        private void btnAddFixed_Click(object sender, EventArgs e)
        {
            var number = "F-" + new Random().Next(1000, 9999);
            _accounts.Add(new FixedAccount(number, 0m));
            RefreshAccountsList();
        }

        private Account GetSelectedAccount()
        {
            if (lvAccounts.SelectedItems.Count == 0) return null;
            return lvAccounts.SelectedItems[0].Tag as Account;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            var acc = GetSelectedAccount();
            if (acc == null)
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            using var f = new AmountForm("Deposit amount");
            if (f.ShowDialog() != DialogResult.OK) return;
            var amount = f.Amount;
            try
            {
                var tx = new DepositTransaction(acc, _history);
                tx.Execute(amount);
                RefreshAccountsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            var acc = GetSelectedAccount();
            if (acc == null)
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            using var f = new AmountForm("Withdraw amount");
            if (f.ShowDialog() != DialogResult.OK) return;
            var amount = f.Amount;
            try
            {
                var tx = new WithdrawTransaction(acc, _history);
                tx.Execute(amount);
                RefreshAccountsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            // optional: could show details
        }
    }
}
