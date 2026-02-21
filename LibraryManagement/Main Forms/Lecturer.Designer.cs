namespace LibraryManagement
{
    partial class Lecturer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Lecturer));
            btnXem = new Button();
            cbStatus = new ComboBox();
            label2 = new Label();
            btnTra = new Button();
            btnMuon = new Button();
            cbBooks = new ComboBox();
            label1 = new Label();
            panel1 = new Panel();
            cbBorrowedBooks = new ComboBox();
            lblBorrowedBooks = new Label();
            txtDescription = new TextBox();
            label3 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnThemSachMoi = new Button();
            btnTaiBan = new Button();
            dgvRequests = new DataGridView();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnXem
            // 
            btnXem.Dock = DockStyle.Fill;
            btnXem.Location = new Point(265, 4);
            btnXem.Margin = new Padding(3, 4, 3, 4);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(125, 39);
            btnXem.TabIndex = 14;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(102, 49);
            cbStatus.Margin = new Padding(3, 4, 3, 4);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(154, 28);
            cbStatus.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 49);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 12;
            label2.Text = "Lọc trạng thái:";
            // 
            // btnTra
            // 
            btnTra.Dock = DockStyle.Fill;
            btnTra.Location = new Point(134, 4);
            btnTra.Margin = new Padding(3, 4, 3, 4);
            btnTra.Name = "btnTra";
            btnTra.Size = new Size(125, 39);
            btnTra.TabIndex = 11;
            btnTra.Text = "Trả";
            btnTra.UseVisualStyleBackColor = true;
            // 
            // btnMuon
            // 
            btnMuon.Dock = DockStyle.Fill;
            btnMuon.Location = new Point(3, 4);
            btnMuon.Margin = new Padding(3, 4, 3, 4);
            btnMuon.Name = "btnMuon";
            btnMuon.Size = new Size(125, 39);
            btnMuon.TabIndex = 10;
            btnMuon.Text = "Mượn";
            btnMuon.UseVisualStyleBackColor = true;
            // 
            // cbBooks
            // 
            cbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBooks.FormattingEnabled = true;
            cbBooks.Location = new Point(82, 0);
            cbBooks.Margin = new Padding(3, 4, 3, 4);
            cbBooks.Name = "cbBooks";
            cbBooks.Size = new Size(173, 28);
            cbBooks.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 8;
            label1.Text = "Chọn sách:";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(cbBorrowedBooks);
            panel1.Controls.Add(lblBorrowedBooks);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cbBooks);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cbStatus);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 30);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(256, 570);
            panel1.TabIndex = 15;
            // 
            // cbBorrowedBooks
            // 
            cbBorrowedBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBorrowedBooks.FormattingEnabled = true;
            cbBorrowedBooks.Location = new Point(102, 140);
            cbBorrowedBooks.Margin = new Padding(3, 4, 3, 4);
            cbBorrowedBooks.Name = "cbBorrowedBooks";
            cbBorrowedBooks.Size = new Size(154, 28);
            cbBorrowedBooks.TabIndex = 17;
            // 
            // lblBorrowedBooks
            // 
            lblBorrowedBooks.AutoSize = true;
            lblBorrowedBooks.Location = new Point(0, 140);
            lblBorrowedBooks.Name = "lblBorrowedBooks";
            lblBorrowedBooks.Size = new Size(98, 20);
            lblBorrowedBooks.TabIndex = 16;
            lblBorrowedBooks.Text = "Sách đang mượn:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(109, 96);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(143, 27);
            txtDescription.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(-2, 96);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 14;
            label3.Text = "Mô tả yêu cầu:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(btnThemSachMoi, 4, 0);
            tableLayoutPanel1.Controls.Add(btnTaiBan, 3, 0);
            tableLayoutPanel1.Controls.Add(btnMuon, 0, 0);
            tableLayoutPanel1.Controls.Add(btnTra, 1, 0);
            tableLayoutPanel1.Controls.Add(btnXem, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(256, 553);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel1.Size = new Size(658, 47);
            tableLayoutPanel1.TabIndex = 16;
            // 
            // btnThemSachMoi
            // 
            btnThemSachMoi.Dock = DockStyle.Fill;
            btnThemSachMoi.Location = new Point(527, 4);
            btnThemSachMoi.Margin = new Padding(3, 4, 3, 4);
            btnThemSachMoi.Name = "btnThemSachMoi";
            btnThemSachMoi.Size = new Size(128, 39);
            btnThemSachMoi.TabIndex = 16;
            btnThemSachMoi.Text = "Thêm sách";
            btnThemSachMoi.UseVisualStyleBackColor = true;
            btnThemSachMoi.Click += btnThemSachMoi_Click_1;
            // 
            // btnTaiBan
            // 
            btnTaiBan.Dock = DockStyle.Fill;
            btnTaiBan.Location = new Point(396, 4);
            btnTaiBan.Margin = new Padding(3, 4, 3, 4);
            btnTaiBan.Name = "btnTaiBan";
            btnTaiBan.Size = new Size(125, 39);
            btnTaiBan.TabIndex = 15;
            btnTaiBan.Text = "Tái bản";
            btnTaiBan.UseVisualStyleBackColor = true;
            btnTaiBan.Click += btnTaiBan_Click_1;
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(256, 30);
            dgvRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.Size = new Size(658, 523);
            dgvRequests.TabIndex = 17;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 3, 0, 3);
            menuStrip1.Size = new Size(914, 30);
            menuStrip1.TabIndex = 18;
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
            logOutToolStripMenuItem.Size = new Size(143, 26);
            logOutToolStripMenuItem.Text = "Log out";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // Lecturer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(dgvRequests);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Lecturer";
            Text = "Lecturer";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnXem;
        private ComboBox cbStatus;
        private Label label2;
        private Button btnTra;
        private Button btnMuon;
        private ComboBox cbBooks;
        private Label label1;
        private Panel panel1;
        private ComboBox cbBorrowedBooks;
        private Label lblBorrowedBooks;
        private TextBox txtDescription;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnThemSachMoi;
        private Button btnTaiBan;
        private DataGridView dgvRequests;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
    }
}