namespace work5
{
    partial class Form1
    {
        private System.Windows.Forms.ListView lvAccounts;
        private System.Windows.Forms.Button btnAddSaving;
        private System.Windows.Forms.Button btnAddFixed;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.DataGridView dgvHistory;

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            Text = "Bank Account Manager";

            // ListView for accounts
            lvAccounts = new ListView();
            lvAccounts.Location = new Point(12, 12);
            lvAccounts.Size = new Size(540, 200);
            lvAccounts.View = View.Details;
            lvAccounts.FullRowSelect = true;
            lvAccounts.GridLines = true;
            lvAccounts.HideSelection = false;
            lvAccounts.Columns.Add("Account #", 140);
            lvAccounts.Columns.Add("Type", 120);
            lvAccounts.Columns.Add("Balance", 120);
            lvAccounts.SelectedIndexChanged += new EventHandler(lvAccounts_SelectedIndexChanged);
            Controls.Add(lvAccounts);

            // Buttons
            btnAddSaving = new Button();
            btnAddSaving.Text = "Add Saving";
            btnAddSaving.Location = new Point(570, 12);
            btnAddSaving.Size = new Size(120, 30);
            btnAddSaving.Click += new EventHandler(btnAddSaving_Click);
            Controls.Add(btnAddSaving);

            btnAddFixed = new Button();
            btnAddFixed.Text = "Add Fixed";
            btnAddFixed.Location = new Point(700, 12);
            btnAddFixed.Size = new Size(120, 30);
            btnAddFixed.Click += new EventHandler(btnAddFixed_Click);
            Controls.Add(btnAddFixed);

            btnDeposit = new Button();
            btnDeposit.Text = "Deposit";
            btnDeposit.Location = new Point(570, 60);
            btnDeposit.Size = new Size(120, 30);
            btnDeposit.Click += new EventHandler(btnDeposit_Click);
            Controls.Add(btnDeposit);

            btnWithdraw = new Button();
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.Location = new Point(700, 60);
            btnWithdraw.Size = new Size(120, 30);
            btnWithdraw.Click += new EventHandler(btnWithdraw_Click);
            Controls.Add(btnWithdraw);

            // DataGridView for transaction history
            dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(12, 230);
            dgvHistory.Size = new Size(840, 270);
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoGenerateColumns = true;
            Controls.Add(dgvHistory);
        }

        #endregion
    }
}
