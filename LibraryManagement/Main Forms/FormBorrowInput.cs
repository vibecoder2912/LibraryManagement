using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormBorrowInput : Form
    {
        public int Quantity { get; private set; }

        public FormBorrowInput(string bookTitle)
        {
            InitializeComponent();
            lblTitle.Text = "Sách: " + bookTitle;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Quantity = (int)numQuantity.Value;
        }
    }
}
