namespace LibraryManagement
{
    partial class FormRequestNewBook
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
            lblInfo = new Label();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblCategory = new Label();
            txtCategory = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblRequestDate = new Label();
            dtpRequestDate = new DateTimePicker();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Arial", 10, FontStyle.Bold);
            lblInfo.Location = new Point(20, 15);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(245, 16);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Nhập thông tin sách muốn yêu cầu:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(59, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Tên sách:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(120, 48);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(260, 23);
            txtTitle.TabIndex = 2;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(20, 90);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(42, 15);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Tác giả:";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(120, 88);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(260, 23);
            txtAuthor.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 130);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(67, 15);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Danh mục:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(120, 128);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(260, 23);
            txtCategory.TabIndex = 6;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 170);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(104, 15);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Số lượng yêu cầu:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(120, 168);
            numQuantity.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(100, 23);
            numQuantity.TabIndex = 8;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRequestDate
            // 
            lblRequestDate.AutoSize = true;
            lblRequestDate.Location = new Point(20, 210);
            lblRequestDate.Name = "lblRequestDate";
            lblRequestDate.Size = new Size(86, 15);
            lblRequestDate.TabIndex = 9;
            lblRequestDate.Text = "Ngày yêu cầu:";
            // 
            // dtpRequestDate
            // 
            dtpRequestDate.Format = DateTimePickerFormat.Short;
            dtpRequestDate.Location = new Point(120, 208);
            dtpRequestDate.Name = "dtpRequestDate";
            dtpRequestDate.Size = new Size(150, 23);
            dtpRequestDate.TabIndex = 10;
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(120, 260);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 23);
            btnOk.TabIndex = 11;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += BtnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(240, 260);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 23);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormRequestNewBook
            // 
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            ClientSize = new Size(400, 320);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(dtpRequestDate);
            Controls.Add(lblRequestDate);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(txtCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(lblInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRequestNewBook";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yêu cầu thêm sách mới";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInfo;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblCategory;
        private TextBox txtCategory;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Label lblRequestDate;
        private DateTimePicker dtpRequestDate;
        private Button btnOk;
        private Button btnCancel;
    }
}
