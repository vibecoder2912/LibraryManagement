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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student));
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            cbBooks = new ComboBox();
            btnMuon = new Button();
            lblBorrowedBooks = new Label();
            cbBorrowedBooks = new ComboBox();
            btnTra = new Button();
            label2 = new Label();
            cbStatus = new ComboBox();
            btnXem = new Button();
            dgvRequests = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(914, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logOutToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(60, 24);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Size = new Size(145, 26);
            logOutToolStripMenuItem.Text = "Log Out";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 40);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 1;
            label1.Text = "Chọn sách:";
            // 
            // cbBooks
            // 
            cbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBooks.FormattingEnabled = true;
            cbBooks.Location = new Point(120, 36);
            cbBooks.Name = "cbBooks";
            cbBooks.Size = new Size(225, 28);
            cbBooks.TabIndex = 2;
            // 
            // btnMuon
            // 
            btnMuon.Location = new Point(360, 35);
            btnMuon.Name = "btnMuon";
            btnMuon.Size = new Size(94, 29);
            btnMuon.TabIndex = 3;
            btnMuon.Text = "Mượn";
            btnMuon.UseVisualStyleBackColor = true;
            // 
            // lblBorrowedBooks
            // 
            lblBorrowedBooks.AutoSize = true;
            lblBorrowedBooks.Location = new Point(12, 80);
            lblBorrowedBooks.Name = "lblBorrowedBooks";
            lblBorrowedBooks.Size = new Size(124, 20);
            lblBorrowedBooks.TabIndex = 4;
            lblBorrowedBooks.Text = "Sách đang mượn:";
            // 
            // cbBorrowedBooks
            // 
            cbBorrowedBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBorrowedBooks.FormattingEnabled = true;
            cbBorrowedBooks.Location = new Point(136, 76);
            cbBorrowedBooks.Name = "cbBorrowedBooks";
            cbBorrowedBooks.Size = new Size(209, 28);
            cbBorrowedBooks.TabIndex = 5;
            // 
            // btnTra
            // 
            btnTra.Location = new Point(360, 75);
            btnTra.Name = "btnTra";
            btnTra.Size = new Size(94, 29);
            btnTra.TabIndex = 6;
            btnTra.Text = "Trả sách";
            btnTra.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(480, 40);
            label2.Name = "label2";
            label2.Size = new Size(137, 20);
            label2.TabIndex = 7;
            label2.Text = "Lọc theo trạng thái:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối" });
            cbStatus.Location = new Point(631, 36);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(151, 28);
            cbStatus.TabIndex = 8;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(800, 35);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(94, 29);
            btnXem.TabIndex = 9;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Location = new Point(12, 130);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.Size = new Size(890, 458);
            dgvRequests.TabIndex = 10;
            // 
            // Student
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(914, 600);
            Controls.Add(dgvRequests);
            Controls.Add(btnXem);
            Controls.Add(cbStatus);
            Controls.Add(label2);
            Controls.Add(btnTra);
            Controls.Add(cbBorrowedBooks);
            Controls.Add(lblBorrowedBooks);
            Controls.Add(btnMuon);
            Controls.Add(cbBooks);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Student";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbBooks;
        private System.Windows.Forms.Button btnMuon;
        private System.Windows.Forms.Label lblBorrowedBooks;
        private System.Windows.Forms.ComboBox cbBorrowedBooks;
        private System.Windows.Forms.Button btnTra;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DataGridView dgvRequests;
    }
}
