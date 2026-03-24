using System;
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

        public FormChooseRequestType(string bookTitle)
        {
            InitializeComponent();
            lblQuestion.Text = $"Sách \"{bookTitle}\" đã có trong thư viện.\nVui lòng chọn hành động:";
        }

        private void BtnReprint_Click(object sender, EventArgs e)
        {
            SelectedChoice = RequestTypeChoice.Reprint;
            this.DialogResult = DialogResult.OK;
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            SelectedChoice = RequestTypeChoice.AddNew;
            this.DialogResult = DialogResult.OK;
        }
    }
}
