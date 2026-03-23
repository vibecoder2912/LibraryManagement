using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormRequestNewBook : Form
    {
        public string BookTitle { get; private set; }
        public string BookAuthor { get; private set; }
        public string BookCategory { get; private set; }
        public int RequestedQuantity { get; private set; }

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private NumericUpDown numQuantity;
        private Button btnOk;
        private Button btnCancel;
        private Label lblInfo;

        public FormRequestNewBook()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Yêu cầu thêm sách mới";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(400, 280);

            lblInfo = new Label
            {
                Text = "Nhập thông tin sách muốn yêu cầu:",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Label lblTitle = new Label
            {
                Text = "Tên sách:",
                Location = new Point(20, 50),
                AutoSize = true
            };

            txtTitle = new TextBox
            {
                Location = new Point(120, 48),
                Width = 260,
                Height = 25
            };

            Label lblAuthor = new Label
            {
                Text = "Tác giả:",
                Location = new Point(20, 90),
                AutoSize = true
            };

            txtAuthor = new TextBox
            {
                Location = new Point(120, 88),
                Width = 260,
                Height = 25
            };

            Label lblCategory = new Label
            {
                Text = "Danh mục:",
                Location = new Point(20, 130),
                AutoSize = true
            };

            txtCategory = new TextBox
            {
                Location = new Point(120, 128),
                Width = 260,
                Height = 25
            };

            Label lblQuantity = new Label
            {
                Text = "Số lượng yêu cầu:",
                Location = new Point(20, 170),
                AutoSize = true
            };

            numQuantity = new NumericUpDown
            {
                Location = new Point(120, 168),
                Width = 100,
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(120, 220),
                Width = 100
            };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button
            {
                Text = "Hủy",
                DialogResult = DialogResult.Cancel,
                Location = new Point(240, 220),
                Width = 100
            };

            this.Controls.Add(lblInfo);
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblAuthor);
            this.Controls.Add(txtAuthor);
            this.Controls.Add(lblCategory);
            this.Controls.Add(txtCategory);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(numQuantity);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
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
        }
    }
}
