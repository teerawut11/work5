using System;
using System.Windows.Forms;

namespace work5
{
    public class AmountForm : Form
    {
        private NumericUpDown nudAmount;
        private Button btnOk;
        private Button btnCancel;

        public decimal Amount => nudAmount.Value;

        public AmountForm(string title)
        {
            Text = title;
            Width = 300;
            Height = 150;
            StartPosition = FormStartPosition.CenterParent;

            nudAmount = new NumericUpDown();
            nudAmount.DecimalPlaces = 2;
            nudAmount.Minimum = 0;
            nudAmount.Maximum = 100000000;
            nudAmount.Location = new System.Drawing.Point(12, 12);
            nudAmount.Width = 260;
            Controls.Add(nudAmount);

            btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Location = new System.Drawing.Point(116, 50);
            btnOk.DialogResult = DialogResult.OK;
            Controls.Add(btnOk);

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new System.Drawing.Point(197, 50);
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
