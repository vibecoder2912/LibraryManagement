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
            dgvRequests = new DataGridView();
            label2 = new Label();
            cbStatus = new ComboBox();
            t = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnRefresh = new Button();
            btnTuChoi = new Button();
            btnDuyet = new Button();
            btnXem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            t.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.Location = new Point(224, 0);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(576, 450);
            dgvRequests.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 12;
            label2.Text = "Lọc trạng thái:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối" });
            cbStatus.Location = new Point(0, 18);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(132, 23);
            cbStatus.TabIndex = 13;
            // 
            // t
            // 
            t.Controls.Add(tableLayoutPanel1);
            t.Controls.Add(btnXem);
            t.Controls.Add(label2);
            t.Controls.Add(cbStatus);
            t.Dock = DockStyle.Left;
            t.Location = new Point(0, 0);
            t.Name = "t";
            t.Size = new Size(224, 450);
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
            tableLayoutPanel1.Location = new Point(0, 418);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(224, 32);
            tableLayoutPanel1.TabIndex = 16;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(151, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 26);
            btnRefresh.TabIndex = 18;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.Red;
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(77, 3);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(68, 26);
            btnTuChoi.TabIndex = 17;
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.FromArgb(0, 192, 0);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(3, 3);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(68, 26);
            btnDuyet.TabIndex = 16;
            btnDuyet.Text = "Duyệt";
            btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(136, 18);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(88, 30);
            btnXem.TabIndex = 15;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // 
            // Librarian
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvRequests);
            Controls.Add(t);
            Name = "Librarian";
            Text = "Librarian";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            t.ResumeLayout(false);
            t.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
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
    }
}