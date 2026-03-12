namespace LibraryManagement.Main_Forms
{
    partial class Librarian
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Librarian));
            panel2 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            btnUpdateBook = new Button();
            btnAddBook = new Button();
            btnReject = new Button();
            btnApprove = new Button();
            txtStatus = new TextBox();
            label7 = new Label();
            txtReturnDate = new TextBox();
            label6 = new Label();
            txtBorrowDate = new TextBox();
            label5 = new Label();
            txtCategory = new TextBox();
            label4 = new Label();
            txtAuthor = new TextBox();
            label3 = new Label();
            txtTitle = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtBookId = new TextBox();
            panel1 = new Panel();
            panel3 = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvPending = new DataGridView();
            tabPage2 = new TabPage();
            dgvBooks = new DataGridView();
            tabPage3 = new TabPage();
            dgvBorrowing = new DataGridView();
            tabPage4 = new TabPage();
            dgvHistory = new DataGridView();
            logouttsmi = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPending).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(229, 30);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(685, 570);
            panel2.TabIndex = 8;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.666667F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.3333359F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 1, 7);
            tableLayoutPanel1.Controls.Add(txtStatus, 1, 6);
            tableLayoutPanel1.Controls.Add(label7, 0, 6);
            tableLayoutPanel1.Controls.Add(txtReturnDate, 1, 5);
            tableLayoutPanel1.Controls.Add(label6, 0, 5);
            tableLayoutPanel1.Controls.Add(txtBorrowDate, 1, 4);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(txtCategory, 1, 3);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(txtAuthor, 1, 2);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(txtTitle, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtBookId, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15.9624414F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 9.389671F));
            tableLayoutPanel1.Size = new Size(685, 570);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 4;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.Controls.Add(btnUpdateBook, 3, 0);
            tableLayoutPanel5.Controls.Add(btnAddBook, 2, 0);
            tableLayoutPanel5.Controls.Add(btnReject, 1, 0);
            tableLayoutPanel5.Controls.Add(btnApprove, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Right;
            tableLayoutPanel5.Location = new Point(314, 520);
            tableLayoutPanel5.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(368, 46);
            tableLayoutPanel5.TabIndex = 21;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Dock = DockStyle.Fill;
            btnUpdateBook.Location = new Point(279, 4);
            btnUpdateBook.Margin = new Padding(3, 4, 3, 4);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(86, 38);
            btnUpdateBook.TabIndex = 3;
            btnUpdateBook.Text = "Câ?p nhâ?t";
            btnUpdateBook.UseVisualStyleBackColor = true;
            // 
            // btnAddBook
            // 
            btnAddBook.Dock = DockStyle.Fill;
            btnAddBook.Location = new Point(187, 4);
            btnAddBook.Margin = new Padding(3, 4, 3, 4);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(86, 38);
            btnAddBook.TabIndex = 2;
            btnAddBook.Text = "Thêm";
            btnAddBook.UseVisualStyleBackColor = true;
            // 
            // btnReject
            // 
            btnReject.Dock = DockStyle.Fill;
            btnReject.Location = new Point(95, 4);
            btnReject.Margin = new Padding(3, 4, 3, 4);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(86, 38);
            btnReject.TabIndex = 1;
            btnReject.Text = "Tu` chô´i";
            btnReject.UseVisualStyleBackColor = true;
            // 
            // btnApprove
            // 
            btnApprove.Dock = DockStyle.Fill;
            btnApprove.Location = new Point(3, 4);
            btnApprove.Margin = new Padding(3, 4, 3, 4);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(86, 38);
            btnApprove.TabIndex = 0;
            btnApprove.Text = "Duyê?t";
            btnApprove.UseVisualStyleBackColor = true;
            // 
            // txtStatus
            // 
            txtStatus.Dock = DockStyle.Fill;
            txtStatus.Location = new Point(103, 430);
            txtStatus.Margin = new Padding(3, 4, 3, 4);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(579, 27);
            txtStatus.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(3, 426);
            label7.Name = "label7";
            label7.Size = new Size(94, 90);
            label7.TabIndex = 18;
            label7.Text = "Tra?ng Tha´i";
            // 
            // txtReturnDate
            // 
            txtReturnDate.Dock = DockStyle.Fill;
            txtReturnDate.Location = new Point(103, 359);
            txtReturnDate.Margin = new Padding(3, 4, 3, 4);
            txtReturnDate.Name = "txtReturnDate";
            txtReturnDate.Size = new Size(579, 27);
            txtReturnDate.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(3, 355);
            label6.Name = "label6";
            label6.Size = new Size(94, 71);
            label6.TabIndex = 10;
            label6.Text = "Nga`y Tra?";
            // 
            // txtBorrowDate
            // 
            txtBorrowDate.Dock = DockStyle.Fill;
            txtBorrowDate.Location = new Point(103, 288);
            txtBorrowDate.Margin = new Padding(3, 4, 3, 4);
            txtBorrowDate.Name = "txtBorrowDate";
            txtBorrowDate.Size = new Size(579, 27);
            txtBorrowDate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(3, 284);
            label5.Name = "label5";
            label5.Size = new Size(94, 71);
            label5.TabIndex = 8;
            label5.Text = "Nga`y Muo?n";
            // 
            // txtCategory
            // 
            txtCategory.Dock = DockStyle.Fill;
            txtCategory.Location = new Point(103, 217);
            txtCategory.Margin = new Padding(3, 4, 3, 4);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(579, 27);
            txtCategory.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 213);
            label4.Name = "label4";
            label4.Size = new Size(94, 71);
            label4.TabIndex = 6;
            label4.Text = "Loa?i Sa´ch";
            // 
            // txtAuthor
            // 
            txtAuthor.Dock = DockStyle.Fill;
            txtAuthor.Location = new Point(103, 146);
            txtAuthor.Margin = new Padding(3, 4, 3, 4);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(579, 27);
            txtAuthor.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 142);
            label3.Name = "label3";
            label3.Size = new Size(94, 71);
            label3.TabIndex = 4;
            label3.Text = "Ta´c Gia?";
            // 
            // txtTitle
            // 
            txtTitle.Dock = DockStyle.Fill;
            txtTitle.Location = new Point(103, 75);
            txtTitle.Margin = new Padding(3, 4, 3, 4);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(579, 27);
            txtTitle.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 71);
            label2.Name = "label2";
            label2.Size = new Size(94, 71);
            label2.TabIndex = 2;
            label2.Text = "Tên sa´ch";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(94, 71);
            label1.TabIndex = 0;
            label1.Text = "Ma~ Sa´ch";
            // 
            // txtBookId
            // 
            txtBookId.Dock = DockStyle.Fill;
            txtBookId.Location = new Point(103, 4);
            txtBookId.Margin = new Padding(3, 4, 3, 4);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(579, 27);
            txtBookId.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 30);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(229, 570);
            panel1.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.Controls.Add(tabControl1);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(229, 570);
            panel3.TabIndex = 5;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(229, 570);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvPending);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(221, 537);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Yêu c?u ch? duy?t";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvPending
            // 
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPending.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPending.Dock = DockStyle.Fill;
            dgvPending.Location = new Point(3, 4);
            dgvPending.Margin = new Padding(3, 4, 3, 4);
            dgvPending.Name = "dgvPending";
            dgvPending.ReadOnly = true;
            dgvPending.RowHeadersWidth = 51;
            dgvPending.Size = new Size(215, 529);
            dgvPending.TabIndex = 4;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvBooks);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(3, 4, 3, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 4, 3, 4);
            tabPage2.Size = new Size(221, 537);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Sách trong thu vi?n";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvBooks
            // 
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(3, 4);
            dgvBooks.Margin = new Padding(3, 4, 3, 4);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.Size = new Size(215, 529);
            dgvBooks.TabIndex = 5;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvBorrowing);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(3, 4, 3, 4);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3, 4, 3, 4);
            tabPage3.Size = new Size(221, 537);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Sách dang du?c mu?n";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvBorrowing
            // 
            dgvBorrowing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowing.Dock = DockStyle.Fill;
            dgvBorrowing.Location = new Point(3, 4);
            dgvBorrowing.Margin = new Padding(3, 4, 3, 4);
            dgvBorrowing.Name = "dgvBorrowing";
            dgvBorrowing.ReadOnly = true;
            dgvBorrowing.RowHeadersWidth = 51;
            dgvBorrowing.Size = new Size(215, 529);
            dgvBorrowing.TabIndex = 6;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgvHistory);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Margin = new Padding(3, 4, 3, 4);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3, 4, 3, 4);
            tabPage4.Size = new Size(221, 537);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "L?ch s? giao d?ch";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvHistory
            // 
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Location = new Point(3, 4);
            dgvHistory.Margin = new Padding(3, 4, 3, 4);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.Size = new Size(215, 529);
            dgvHistory.TabIndex = 7;
            // 
            // logouttsmi
            // 
            logouttsmi.Name = "logouttsmi";
            logouttsmi.Size = new Size(160, 26);
            logouttsmi.Text = "Ðang xuâ´t";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(914, 30);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { logouttsmi });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(52, 24);
            toolStripMenuItem1.Text = "help";
            // 
            // Librarian
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "Librarian";
            Text = "Librarian";
            panel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPending).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrowing).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtStatus;
        private Label label7;
        private TextBox txtReturnDate;
        private Label label6;
        private TextBox txtBorrowDate;
        private Label label5;
        private TextBox txtCategory;
        private Label label4;
        private TextBox txtAuthor;
        private Label label3;
        private TextBox txtTitle;
        private Label label2;
        private Label label1;
        private TextBox txtBookId;
        private Panel panel1;
        private Panel panel3;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvPending;
        private TabPage tabPage2;
        private DataGridView dgvBooks;
        private TabPage tabPage3;
        private DataGridView dgvBorrowing;
        private TabPage tabPage4;
        private DataGridView dgvHistory;
        private ToolStripMenuItem logouttsmi;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private TableLayoutPanel tableLayoutPanel5;
        private Button btnUpdateBook;
        private Button btnAddBook;
        private Button btnReject;
        private Button btnApprove;
    }
}