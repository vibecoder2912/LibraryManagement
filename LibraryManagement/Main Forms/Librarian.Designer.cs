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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Librarian));
            dgvRequests = new DataGridView();
            label2 = new Label();
            cbStatus = new ComboBox();
            t = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnRefresh = new Button();
            btnTuChoi = new Button();
            btnDuyet = new Button();
            btnXem = new Button();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            t.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(256, 0);
            dgvRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(658, 600);
            dgvRequests.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-1, 28);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 12;
            label2.Text = "Lọc trạng thái:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối" });
            cbStatus.Location = new Point(-1, 52);
            cbStatus.Margin = new Padding(3, 4, 3, 4);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(150, 28);
            cbStatus.TabIndex = 13;
            // 
            // t
            // 
            t.Controls.Add(tableLayoutPanel1);
            t.Controls.Add(btnXem);
            t.Controls.Add(label2);
            t.Controls.Add(cbStatus);
            t.Controls.Add(menuStrip1);
            t.Dock = DockStyle.Left;
            t.Location = new Point(0, 0);
            t.Margin = new Padding(3, 4, 3, 4);
            t.Name = "t";
            t.Size = new Size(256, 600);
            t.TabIndex = 18;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(btnRefresh, 2, 0);
            tableLayoutPanel1.Controls.Add(btnTuChoi, 1, 0);
            tableLayoutPanel1.Controls.Add(btnDuyet, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 557);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tableLayoutPanel1.Size = new Size(256, 43);
            tableLayoutPanel1.TabIndex = 16;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(173, 4);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 35);
            btnRefresh.TabIndex = 18;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.Red;
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(88, 4);
            btnTuChoi.Margin = new Padding(3, 4, 3, 4);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(78, 35);
            btnTuChoi.TabIndex = 17;
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.FromArgb(0, 192, 0);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(3, 4);
            btnDuyet.Margin = new Padding(3, 4, 3, 4);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(78, 35);
            btnDuyet.TabIndex = 16;
            btnDuyet.Text = "Duyệt";
            btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(152, 45);
            btnXem.Margin = new Padding(3, 4, 3, 4);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(101, 40);
            btnXem.TabIndex = 15;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(256, 28);
            menuStrip1.TabIndex = 17;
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
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Librarian
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(dgvRequests);
            Controls.Add(t);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Librarian";
            Text = "Librarian";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            t.ResumeLayout(false);
            t.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRequests;
        private Label label2;
        private ComboBox cbStatus;
        private Panel t;
        private Button btnXem;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnRefresh;
        private Button btnTuChoi;
        private Button btnDuyet;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
    }
}