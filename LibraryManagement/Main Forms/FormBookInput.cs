using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement.Main_Forms
{
    public partial class FormBookInput : Form
    {
        public string BookTitle { get; private set; } = string.Empty;
        public string Author { get; private set; } = string.Empty;
        public string Category { get; private set; } = string.Empty;
        public int TotalQuantity { get; private set; }

        // Constructor for Add mode
        public FormBookInput()
        {
            InitializeComponent();
        }

        // Constructor for Edit mode
        public FormBookInput(string title, string author, string category, int totalQuantity)
        {
            InitializeComponent();
            txtTitle.Text = title;
            txtAuthor.Text = author;
            txtCategory.Text = category;
            txtTotalQuantity.Text = totalQuantity.ToString();
            this.Text = "Cập nhật thông tin sách";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
       string.IsNullOrWhiteSpace(txtAuthor.Text) ||
       string.IsNullOrWhiteSpace(txtCategory.Text) ||
       string.IsNullOrWhiteSpace(txtTotalQuantity.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!int.TryParse(txtTotalQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Số lượng phải là số > 0!");
                return;
            }

            BookTitle = txtTitle.Text;
            Author = txtAuthor.Text;
            Category = txtCategory.Text;
            TotalQuantity = quantity;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
