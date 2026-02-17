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
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 35);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Chọn sách:";
            // 
            // cbBooks
            // 
            cbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBooks.FormattingEnabled = true;
            cbBooks.Location = new Point(83, 31);
            cbBooks.Margin = new Padding(3, 4, 3, 4);
            cbBooks.Name = "cbBooks";
            cbBooks.Size = new Size(138, 28);
            cbBooks.TabIndex = 1;
            // 
            // btnMuon
            // 
            btnMuon.Location = new Point(254, 28);
            btnMuon.Margin = new Padding(3, 4, 3, 4);
            btnMuon.Name = "btnMuon";
            btnMuon.Size = new Size(86, 31);
            btnMuon.TabIndex = 2;
            btnMuon.Text = "Mượn";
            btnMuon.UseVisualStyleBackColor = true;
            // 
            // btnTra
            // 
            btnTra.Location = new Point(361, 28);
            btnTra.Margin = new Padding(3, 4, 3, 4);
            btnTra.Name = "btnTra";
            btnTra.Size = new Size(86, 31);
            btnTra.TabIndex = 3;
            btnTra.Text = "Trả";
            btnTra.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 80);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 4;
            label2.Text = "Lọc trạng thái:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(102, 80);
            cbStatus.Margin = new Padding(3, 4, 3, 4);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(138, 28);
            cbStatus.TabIndex = 5;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(270, 80);
            btnXem.Margin = new Padding(3, 4, 3, 4);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(86, 31);
            btnXem.TabIndex = 6;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Bottom;
            dgvRequests.Location = new Point(0, 116);
            dgvRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.Size = new Size(914, 484);
            dgvRequests.TabIndex = 7;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(914, 28);
            menuStrip1.TabIndex = 8;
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
            logOutToolStripMenuItem.Size = new Size(224, 26);
            logOutToolStripMenuItem.Text = "Log out";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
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
            Controls.Add(btnMuon);
            Controls.Add(cbBooks);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Student";
            Text = "Student";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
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
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
    }
}