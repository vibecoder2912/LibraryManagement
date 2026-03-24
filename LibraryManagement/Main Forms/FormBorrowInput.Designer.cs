namespace LibraryManagement
{
    partial class FormBorrowInput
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
            lblTitle = new Label();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            lblTitle.MaximumSize = new Size(260, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(54, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sách: ";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 60);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(61, 15);
            lblQuantity.TabIndex = 1;
            lblQuantity.Text = "Số lượng:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(100, 58);
            numQuantity.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(100, 23);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(60, 100);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(80, 23);
            btnOk.TabIndex = 3;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += BtnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(160, 100);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 23);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormBorrowInput
            // 
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            ClientSize = new Size(300, 150);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBorrowInput";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mượn sách";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnOk;
        private Button btnCancel;
    }
}
