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
            panel2 = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            dgvAvailable = new DataGridView();
            panel3 = new Panel();
            cbloaisach1 = new ComboBox();
            label10 = new Label();
            panel1 = new Panel();
            cbtacgia1 = new ComboBox();
            label9 = new Label();
            panel4 = new Panel();
            cbtensach1 = new ComboBox();
            label8 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            btnBorrow = new Button();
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
            tabPage2 = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel5 = new Panel();
            comboBox1 = new ComboBox();
            label11 = new Label();
            panel6 = new Panel();
            comboBox2 = new ComboBox();
            label12 = new Label();
            dgvBorrowed = new DataGridView();
            panel7 = new Panel();
            comboBox3 = new ComboBox();
            label13 = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            button3 = new Button();
            btnReturn = new Button();
            textBox1 = new TextBox();
            label14 = new Label();
            textBox2 = new TextBox();
            label15 = new Label();
            textBox3 = new TextBox();
            label16 = new Label();
            textBox4 = new TextBox();
            label17 = new Label();
            textBox5 = new TextBox();
            label18 = new Label();
            textBox6 = new TextBox();
            label19 = new Label();
            label20 = new Label();
            textBox7 = new TextBox();
            logouttsmi = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            đôiMâtKhâuToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            panel2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailable).BeginInit();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowed).BeginInit();
            panel7.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(tabControl1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(946, 426);
            panel2.TabIndex = 5;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(946, 426);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel2);
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(938, 398);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Sách có sẵn";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(dgvAvailable, 0, 3);
            tableLayoutPanel2.Controls.Add(panel3, 0, 2);
            tableLayoutPanel2.Controls.Add(panel1, 0, 1);
            tableLayoutPanel2.Controls.Add(panel4, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 5.72792339F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 5.966587F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 5.966587F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 82.3389053F));
            tableLayoutPanel2.Size = new Size(344, 392);
            tableLayoutPanel2.TabIndex = 3;
            // 
            // dgvAvailable
            // 
            dgvAvailable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailable.Dock = DockStyle.Fill;
            dgvAvailable.Location = new Point(3, 71);
            dgvAvailable.Name = "dgvAvailable";
            dgvAvailable.ReadOnly = true;
            dgvAvailable.RowHeadersWidth = 51;
            dgvAvailable.Size = new Size(338, 318);
            dgvAvailable.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.Controls.Add(cbloaisach1);
            panel3.Controls.Add(label10);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 48);
            panel3.Name = "panel3";
            panel3.Size = new Size(338, 17);
            panel3.TabIndex = 5;
            // 
            // cbloaisach1
            // 
            cbloaisach1.Dock = DockStyle.Right;
            cbloaisach1.FormattingEnabled = true;
            cbloaisach1.Location = new Point(61, 0);
            cbloaisach1.Name = "cbloaisach1";
            cbloaisach1.Size = new Size(277, 23);
            cbloaisach1.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Left;
            label10.Location = new Point(0, 0);
            label10.Name = "label10";
            label10.Size = new Size(56, 15);
            label10.TabIndex = 0;
            label10.Text = "Loại sách";
            // 
            // panel1
            // 
            panel1.Controls.Add(cbtacgia1);
            panel1.Controls.Add(label9);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(338, 17);
            panel1.TabIndex = 4;
            // 
            // cbtacgia1
            // 
            cbtacgia1.Dock = DockStyle.Right;
            cbtacgia1.FormattingEnabled = true;
            cbtacgia1.Location = new Point(61, 0);
            cbtacgia1.Name = "cbtacgia1";
            cbtacgia1.Size = new Size(277, 23);
            cbtacgia1.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Left;
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(43, 15);
            label9.TabIndex = 0;
            label9.Text = "Tác giả";
            // 
            // panel4
            // 
            panel4.Controls.Add(cbtensach1);
            panel4.Controls.Add(label8);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(338, 16);
            panel4.TabIndex = 0;
            // 
            // cbtensach1
            // 
            cbtensach1.Dock = DockStyle.Right;
            cbtensach1.FormattingEnabled = true;
            cbtensach1.Location = new Point(61, 0);
            cbtensach1.Name = "cbtensach1";
            cbtensach1.Size = new Size(277, 23);
            cbtensach1.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Left;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(52, 15);
            label8.TabIndex = 0;
            label8.Text = "Tên sách";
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
            tableLayoutPanel1.Dock = DockStyle.Right;
            tableLayoutPanel1.Location = new Point(347, 3);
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
            tableLayoutPanel1.Size = new Size(588, 392);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Controls.Add(btnBorrow, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Right;
            tableLayoutPanel5.Location = new Point(486, 353);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(99, 36);
            tableLayoutPanel5.TabIndex = 21;
            // 
            // btnBorrow
            // 
            btnBorrow.Dock = DockStyle.Fill;
            btnBorrow.Location = new Point(3, 3);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(93, 30);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "Mượn";
            btnBorrow.UseVisualStyleBackColor = true;
            // 
            // txtStatus
            // 
            txtStatus.Dock = DockStyle.Fill;
            txtStatus.Location = new Point(89, 291);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(496, 23);
            txtStatus.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(3, 288);
            label7.Name = "label7";
            label7.Size = new Size(80, 62);
            label7.TabIndex = 18;
            label7.Text = "Trạng thái";
            // 
            // txtReturnDate
            // 
            txtReturnDate.Dock = DockStyle.Fill;
            txtReturnDate.Location = new Point(89, 243);
            txtReturnDate.Name = "txtReturnDate";
            txtReturnDate.Size = new Size(496, 23);
            txtReturnDate.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(3, 240);
            label6.Name = "label6";
            label6.Size = new Size(80, 48);
            label6.TabIndex = 10;
            label6.Text = "Ngày trả";
            // 
            // txtBorrowDate
            // 
            txtBorrowDate.Dock = DockStyle.Fill;
            txtBorrowDate.Location = new Point(89, 195);
            txtBorrowDate.Name = "txtBorrowDate";
            txtBorrowDate.Size = new Size(496, 23);
            txtBorrowDate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(3, 192);
            label5.Name = "label5";
            label5.Size = new Size(80, 48);
            label5.TabIndex = 8;
            label5.Text = "Ngày mượn";
            // 
            // txtCategory
            // 
            txtCategory.Dock = DockStyle.Fill;
            txtCategory.Location = new Point(89, 147);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(496, 23);
            txtCategory.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 144);
            label4.Name = "label4";
            label4.Size = new Size(80, 48);
            label4.TabIndex = 6;
            label4.Text = "Loại sách";
            // 
            // txtAuthor
            // 
            txtAuthor.Dock = DockStyle.Fill;
            txtAuthor.Location = new Point(89, 99);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(496, 23);
            txtAuthor.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 96);
            label3.Name = "label3";
            label3.Size = new Size(80, 48);
            label3.TabIndex = 4;
            label3.Text = "Tác giả";
            // 
            // txtTitle
            // 
            txtTitle.Dock = DockStyle.Fill;
            txtTitle.Location = new Point(89, 51);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(496, 23);
            txtTitle.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 48);
            label2.Name = "label2";
            label2.Size = new Size(80, 48);
            label2.TabIndex = 2;
            label2.Text = "Tên sách";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 48);
            label1.TabIndex = 0;
            label1.Text = "Mã sách";
            // 
            // txtBookId
            // 
            txtBookId.Dock = DockStyle.Fill;
            txtBookId.Location = new Point(89, 3);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(496, 23);
            txtBookId.TabIndex = 1;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel3);
            tabPage2.Controls.Add(tableLayoutPanel4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(938, 398);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Sách dã mượn";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(panel5, 0, 2);
            tableLayoutPanel3.Controls.Add(panel6, 0, 1);
            tableLayoutPanel3.Controls.Add(dgvBorrowed, 0, 3);
            tableLayoutPanel3.Controls.Add(panel7, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 5.72792339F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 5.966587F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 5.966587F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 82.3389053F));
            tableLayoutPanel3.Size = new Size(334, 392);
            tableLayoutPanel3.TabIndex = 6;
            // 
            // panel5
            // 
            panel5.Controls.Add(comboBox1);
            panel5.Controls.Add(label11);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 48);
            panel5.Name = "panel5";
            panel5.Size = new Size(328, 17);
            panel5.TabIndex = 5;
            // 
            // comboBox1
            // 
            comboBox1.Dock = DockStyle.Right;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(51, 0);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(277, 23);
            comboBox1.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Left;
            label11.Location = new Point(0, 0);
            label11.Name = "label11";
            label11.Size = new Size(56, 15);
            label11.TabIndex = 0;
            label11.Text = "Loại sách";
            // 
            // panel6
            // 
            panel6.Controls.Add(comboBox2);
            panel6.Controls.Add(label12);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(3, 25);
            panel6.Name = "panel6";
            panel6.Size = new Size(328, 17);
            panel6.TabIndex = 4;
            // 
            // comboBox2
            // 
            comboBox2.Dock = DockStyle.Right;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(51, 0);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(277, 23);
            comboBox2.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Left;
            label12.Location = new Point(0, 0);
            label12.Name = "label12";
            label12.Size = new Size(43, 15);
            label12.TabIndex = 0;
            label12.Text = "Tác giả";
            // 
            // dgvBorrowed
            // 
            dgvBorrowed.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowed.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowed.Dock = DockStyle.Fill;
            dgvBorrowed.Location = new Point(3, 71);
            dgvBorrowed.Name = "dgvBorrowed";
            dgvBorrowed.ReadOnly = true;
            dgvBorrowed.RowHeadersWidth = 51;
            dgvBorrowed.Size = new Size(328, 318);
            dgvBorrowed.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.Controls.Add(comboBox3);
            panel7.Controls.Add(label13);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(3, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(328, 16);
            panel7.TabIndex = 0;
            // 
            // comboBox3
            // 
            comboBox3.Dock = DockStyle.Right;
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(51, 0);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(277, 23);
            comboBox3.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Dock = DockStyle.Left;
            label13.Location = new Point(0, 0);
            label13.Name = "label13";
            label13.Size = new Size(52, 15);
            label13.TabIndex = 0;
            label13.Text = "Tên sách";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.666667F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.3333359F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel6, 1, 7);
            tableLayoutPanel4.Controls.Add(textBox1, 1, 6);
            tableLayoutPanel4.Controls.Add(label14, 0, 6);
            tableLayoutPanel4.Controls.Add(textBox2, 1, 5);
            tableLayoutPanel4.Controls.Add(label15, 0, 5);
            tableLayoutPanel4.Controls.Add(textBox3, 1, 4);
            tableLayoutPanel4.Controls.Add(label16, 0, 4);
            tableLayoutPanel4.Controls.Add(textBox4, 1, 3);
            tableLayoutPanel4.Controls.Add(label17, 0, 3);
            tableLayoutPanel4.Controls.Add(textBox5, 1, 2);
            tableLayoutPanel4.Controls.Add(label18, 0, 2);
            tableLayoutPanel4.Controls.Add(textBox6, 1, 1);
            tableLayoutPanel4.Controls.Add(label19, 0, 1);
            tableLayoutPanel4.Controls.Add(label20, 0, 0);
            tableLayoutPanel4.Controls.Add(textBox7, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Right;
            tableLayoutPanel4.Location = new Point(337, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 8;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 15.9624414F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 9.389671F));
            tableLayoutPanel4.Size = new Size(598, 392);
            tableLayoutPanel4.TabIndex = 5;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.Controls.Add(button3, 1, 0);
            tableLayoutPanel6.Controls.Add(btnReturn, 0, 0);
            tableLayoutPanel6.Dock = DockStyle.Right;
            tableLayoutPanel6.Location = new Point(426, 353);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new Size(169, 36);
            tableLayoutPanel6.TabIndex = 21;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Fill;
            button3.Location = new Point(87, 3);
            button3.Name = "button3";
            button3.Size = new Size(79, 30);
            button3.TabIndex = 2;
            button3.Text = "Gia Hạn";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnReturn
            // 
            btnReturn.Dock = DockStyle.Fill;
            btnReturn.Location = new Point(3, 3);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(78, 30);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "Trả";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(90, 291);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(505, 23);
            textBox1.TabIndex = 19;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Dock = DockStyle.Fill;
            label14.Location = new Point(3, 288);
            label14.Name = "label14";
            label14.Size = new Size(81, 62);
            label14.TabIndex = 18;
            label14.Text = "Trạng thái";
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(90, 243);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(505, 23);
            textBox2.TabIndex = 11;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Dock = DockStyle.Fill;
            label15.Location = new Point(3, 240);
            label15.Name = "label15";
            label15.Size = new Size(81, 48);
            label15.TabIndex = 10;
            label15.Text = "Ngày trả";
            // 
            // textBox3
            // 
            textBox3.Dock = DockStyle.Fill;
            textBox3.Location = new Point(90, 195);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(505, 23);
            textBox3.TabIndex = 9;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Dock = DockStyle.Fill;
            label16.Location = new Point(3, 192);
            label16.Name = "label16";
            label16.Size = new Size(81, 48);
            label16.TabIndex = 8;
            label16.Text = "Ngày mượn";
            // 
            // textBox4
            // 
            textBox4.Dock = DockStyle.Fill;
            textBox4.Location = new Point(90, 147);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(505, 23);
            textBox4.TabIndex = 7;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Dock = DockStyle.Fill;
            label17.Location = new Point(3, 144);
            label17.Name = "label17";
            label17.Size = new Size(81, 48);
            label17.TabIndex = 6;
            label17.Text = "Loại sách";
            // 
            // textBox5
            // 
            textBox5.Dock = DockStyle.Fill;
            textBox5.Location = new Point(90, 99);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(505, 23);
            textBox5.TabIndex = 5;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Dock = DockStyle.Fill;
            label18.Location = new Point(3, 96);
            label18.Name = "label18";
            label18.Size = new Size(81, 48);
            label18.TabIndex = 4;
            label18.Text = "Tác giả";
            // 
            // textBox6
            // 
            textBox6.Dock = DockStyle.Fill;
            textBox6.Location = new Point(90, 51);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(505, 23);
            textBox6.TabIndex = 3;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Dock = DockStyle.Fill;
            label19.Location = new Point(3, 48);
            label19.Name = "label19";
            label19.Size = new Size(81, 48);
            label19.TabIndex = 2;
            label19.Text = "Tên sách";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Dock = DockStyle.Fill;
            label20.Location = new Point(3, 0);
            label20.Name = "label20";
            label20.Size = new Size(81, 48);
            label20.TabIndex = 0;
            label20.Text = "Mã sách";
            // 
            // textBox7
            // 
            textBox7.Dock = DockStyle.Fill;
            textBox7.Location = new Point(90, 3);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(505, 23);
            textBox7.TabIndex = 1;
            // 
            // logouttsmi
            // 
            logouttsmi.Name = "logouttsmi";
            logouttsmi.Size = new Size(180, 22);
            logouttsmi.Text = "Ðang xuâ´t";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { logouttsmi, đôiMâtKhâuToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(42, 20);
            toolStripMenuItem1.Text = "help";
            // 
            // đôiMâtKhâuToolStripMenuItem
            // 
            đôiMâtKhâuToolStripMenuItem.Name = "đôiMâtKhâuToolStripMenuItem";
            đôiMâtKhâuToolStripMenuItem.Size = new Size(180, 22);
            đôiMâtKhâuToolStripMenuItem.Text = "Đổi mật khẩu";
            đôiMâtKhâuToolStripMenuItem.Click += đôiMâtKhâuToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(946, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // Student
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(946, 450);
            Controls.Add(panel2);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Student";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student";
            Load += Student_Load_1;
            panel2.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAvailable).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowed).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Panel panel2;
        private ToolStripMenuItem logouttsmi;
        private ToolStripMenuItem toolStripMenuItem1;
        private MenuStrip menuStrip1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvBorrowed;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel5;
        private Button btnBorrow;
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
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridView dgvAvailable;
        private Panel panel3;
        private ComboBox cbloaisach1;
        private Label label10;
        private Panel panel1;
        private ComboBox cbtacgia1;
        private Label label9;
        private Panel panel4;
        private ComboBox cbtensach1;
        private Label label8;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel5;
        private ComboBox comboBox1;
        private Label label11;
        private Panel panel6;
        private ComboBox comboBox2;
        private Label label12;
        private Panel panel7;
        private ComboBox comboBox3;
        private Label label13;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel6;
        private Button button3;
        private Button btnReturn;
        private TextBox textBox1;
        private Label label14;
        private TextBox textBox2;
        private Label label15;
        private TextBox textBox3;
        private Label label16;
        private TextBox textBox4;
        private Label label17;
        private TextBox textBox5;
        private Label label18;
        private TextBox textBox6;
        private Label label19;
        private Label label20;
        private TextBox textBox7;
        private ToolStripMenuItem đôiMâtKhâuToolStripMenuItem;
    }
}

