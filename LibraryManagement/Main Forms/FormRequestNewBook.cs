using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormRequestNewBook : Form
    {
        public string BookTitle { get; private set; } = string.Empty;
        public string BookAuthor { get; private set; } = string.Empty;
        public string BookCategory { get; private set; } = string.Empty;
        public int RequestedQuantity { get; private set; }
        public DateTime RequestDate { get; private set; }

        public FormRequestNewBook()
        {
            InitializeComponent();
            dtpRequestDate.Value = DateTime.Now;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookTitle = txtTitle.Text.Trim();
            BookAuthor = txtAuthor.Text.Trim();
            BookCategory = txtCategory.Text.Trim();
            RequestedQuantity = (int)numQuantity.Value;
            RequestDate = dtpRequestDate.Value;
        }
    }
}
