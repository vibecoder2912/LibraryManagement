namespace LibraryManagement
{
    partial class FormChooseRequestType
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblQuestion = new Label();
            btnReprint = new Button();
            btnAddNew = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(20, 20);
            lblQuestion.MaximumSize = new Size(410, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(330, 30);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "Sách đã có trong thư viện.\r\nVui lòng chọn hành động:";
            // 
            // btnReprint
            // 
            btnReprint.Location = new Point(20, 80);
            btnReprint.Name = "btnReprint";
            btnReprint.Size = new Size(180, 80);
            btnReprint.TabIndex = 1;
            btnReprint.Text = "Yêu cầu Tái bản";
            btnReprint.TextAlign = ContentAlignment.MiddleCenter;
            btnReprint.UseVisualStyleBackColor = true;
            btnReprint.Click += BtnReprint_Click;
            // 
            // btnAddNew
            // 
            btnAddNew.Location = new Point(240, 80);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(180, 80);
            btnAddNew.TabIndex = 2;
            btnAddNew.Text = "Yêu cầu Thêm sách mới\r\n(với thông tin chi tiết)";
            btnAddNew.TextAlign = ContentAlignment.MiddleCenter;
            btnAddNew.UseVisualStyleBackColor = true;
            btnAddNew.Click += BtnAddNew_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(175, 180);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 23);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormChooseRequestType
            // 
            CancelButton = btnCancel;
            ClientSize = new Size(450, 230);
            Controls.Add(btnCancel);
            Controls.Add(btnAddNew);
            Controls.Add(btnReprint);
            Controls.Add(lblQuestion);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChooseRequestType";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chọn loại yêu cầu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblQuestion;
        private Button btnReprint;
        private Button btnAddNew;
        private Button btnCancel;
    }
}
