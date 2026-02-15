namespace LibraryManagement
{
    partial class Student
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
            label1 = new Label();
            cbBooks = new ComboBox();
            btnMuon = new Button();
            btnTra = new Button();
            label2 = new Label();
            cbStatus = new ComboBox();
            btnXem = new Button();
            dgvRequests = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(2, 18);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Chọn sách:";
            // 
            // cbBooks
            // 
            cbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBooks.FormattingEnabled = true;
            cbBooks.Location = new Point(74, 15);
            cbBooks.Name = "cbBooks";
            cbBooks.Size = new Size(121, 23);
            cbBooks.TabIndex = 1;
            // 
            // btnMuon
            // 
            btnMuon.Location = new Point(224, 13);
            btnMuon.Name = "btnMuon";
            btnMuon.Size = new Size(75, 23);
            btnMuon.TabIndex = 2;
            btnMuon.Text = "Mượn";
            btnMuon.UseVisualStyleBackColor = true;
            // 
            // btnTra
            // 
            btnTra.Location = new Point(318, 13);
            btnTra.Name = "btnTra";
            btnTra.Size = new Size(75, 23);
            btnTra.TabIndex = 3;
            btnTra.Text = "Trả";
            btnTra.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 52);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 4;
            label2.Text = "Lọc trạng thái:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(91, 52);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(121, 23);
            cbStatus.TabIndex = 5;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(238, 52);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(75, 23);
            btnXem.TabIndex = 6;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Bottom;
            dgvRequests.Location = new Point(0, 81);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.Size = new Size(800, 369);
            dgvRequests.TabIndex = 7;
            // 
            // Student
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvRequests);
            Controls.Add(btnXem);
            Controls.Add(cbStatus);
            Controls.Add(label2);
            Controls.Add(btnTra);
            Controls.Add(btnMuon);
            Controls.Add(cbBooks);
            Controls.Add(label1);
            Name = "Student";
            Text = "Student";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbBooks;
        private Button btnMuon;
        private Button btnTra;
        private Label label2;
        private ComboBox cbStatus;
        private Button btnXem;
        private DataGridView dgvRequests;
    }
}