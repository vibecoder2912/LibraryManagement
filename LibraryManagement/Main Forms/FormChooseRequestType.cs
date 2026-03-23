using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class FormChooseRequestType : Form
    {
        public enum RequestTypeChoice
        {
            Reprint,      // TaiBan
            AddNew,       // ThemSachMoi
            Borrow,       // Muon (cancel)
            Cancel
        }

        public RequestTypeChoice SelectedChoice { get; private set; }

        private Button btnReprint;
        private Button btnAddNew;
        private Button btnCancel;
        private Label lblQuestion;

        public FormChooseRequestType(string bookTitle)
        {
            InitializeComponent(bookTitle);
        }

        private void InitializeComponent(string bookTitle)
        {
            this.Text = "Chọn loại yêu cầu";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(450, 230);

            lblQuestion = new Label
            {
                Text = $"Sách \"{bookTitle}\" đã có trong thư viện.\nVui lòng chọn hành động:",
                Location = new Point(20, 20),
                AutoSize = true,
                MaximumSize = new Size(410, 0)
            };

            btnReprint = new Button
            {
                Text = "Yêu cầu Tái bản",
                Location = new Point(20, 80),
                Width = 180,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnReprint.Click += (s, e) =>
            {
                SelectedChoice = RequestTypeChoice.Reprint;
                this.DialogResult = DialogResult.OK;
            };

            btnAddNew = new Button
            {
                Text = "Yêu cầu Thêm sách mới\n(với thông tin chi tiết)",
                Location = new Point(240, 80),
                Width = 180,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnAddNew.Click += (s, e) =>
            {
                SelectedChoice = RequestTypeChoice.AddNew;
                this.DialogResult = DialogResult.OK;
            };

            btnCancel = new Button
            {
                Text = "Hủy",
                DialogResult = DialogResult.Cancel,
                Location = new Point(175, 180),
                Width = 100
            };

            this.Controls.Add(lblQuestion);
            this.Controls.Add(btnReprint);
            this.Controls.Add(btnAddNew);
            this.Controls.Add(btnCancel);

            this.CancelButton = btnCancel;
        }
    }
}
