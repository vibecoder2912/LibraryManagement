using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormBorrowInput : Form
    {
        public int Quantity { get; private set; }

        private NumericUpDown numQuantity;
        private Button btnOk;
        private Button btnCancel;

        public FormBorrowInput(string bookTitle)
        {
            InitializeComponent(bookTitle);
        }

        private void InitializeComponent(string bookTitle)
        {
            this.Text = "Mượn sách";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(300, 150);

            Label lblTitle = new Label
            {
                Text = "Sách: " + bookTitle,
                Location = new Point(20, 20),
                AutoSize = true,
                MaximumSize = new Size(260, 0)
            };

            Label lblQuantity = new Label
            {
                Text = "Số lượng:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            numQuantity = new NumericUpDown
            {
                Location = new Point(100, 58),
                Width = 100,
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(60, 100),
                Width = 80
            };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button
            {
                Text = "Hủy",
                DialogResult = DialogResult.Cancel,
                Location = new Point(160, 100),
                Width = 80
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(numQuantity);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Quantity = (int)numQuantity.Value;
        }
    }
}
