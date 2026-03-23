namespace LibraryManagement.Main_Forms
{
    partial class Admin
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
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            splitContainer1 = new SplitContainer();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel4 = new Panel();
            button4 = new Button();
            textBox17 = new TextBox();
            label8 = new Label();
            panel1 = new Panel();
            cbvaitro = new ComboBox();
            label9 = new Label();
            dgvAvailable = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            tableLayoutPanel1 = new TableLayoutPanel();
            cbrole = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            txtusername = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtuserId = new TextBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            btndelete = new Button();
            btnchange = new Button();
            cbtype = new ComboBox();
            tabPage4 = new TabPage();
            splitContainer2 = new SplitContainer();
            tableLayoutPanel4 = new TableLayoutPanel();
            panel2 = new Panel();
            button1 = new Button();
            textBox1 = new TextBox();
            label5 = new Label();
            panel3 = new Panel();
            comboBox1 = new ComboBox();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            tableLayoutPanel8 = new TableLayoutPanel();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            btnsend = new Button();
            label31 = new Label();
            textBox2 = new TextBox();
            label32 = new Label();
            label33 = new Label();
            textBox19 = new TextBox();
            label34 = new Label();
            textBox20 = new TextBox();
            label35 = new Label();
            txt = new TextBox();
            label36 = new Label();
            tabControl2.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel4.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailable).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tableLayoutPanel8.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(tabPage3);
            tabControl2.Controls.Add(tabPage4);
            tabControl2.Dock = DockStyle.Fill;
            tabControl2.Location = new Point(0, 0);
            tabControl2.Margin = new Padding(3, 4, 3, 4);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(861, 652);
            tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(splitContainer1);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(3, 4, 3, 4);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3, 4, 3, 4);
            tabPage3.Size = new Size(853, 619);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "Quản lý người dùng";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(3, 4);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new Size(847, 611);
            splitContainer1.SplitterDistance = 375;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 3;
            splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel4, 0, 0);
            tableLayoutPanel2.Controls.Add(panel1, 0, 1);
            tableLayoutPanel2.Controls.Add(dgvAvailable, 0, 2);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 84F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel2.Size = new Size(375, 611);
            tableLayoutPanel2.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.Controls.Add(button4);
            panel4.Controls.Add(textBox17);
            panel4.Controls.Add(label8);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 4);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(369, 40);
            panel4.TabIndex = 6;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Right;
            button4.Location = new Point(283, 0);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(86, 40);
            button4.TabIndex = 2;
            button4.Text = "Tìm";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox17
            // 
            textBox17.Dock = DockStyle.Left;
            textBox17.Location = new Point(0, 0);
            textBox17.Margin = new Padding(3, 4, 3, 4);
            textBox17.Name = "textBox17";
            textBox17.Size = new Size(297, 27);
            textBox17.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Left;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(0, 20);
            label8.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(cbvaitro);
            panel1.Controls.Add(label9);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 52);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(369, 40);
            panel1.TabIndex = 4;
            // 
            // cbvaitro
            // 
            cbvaitro.Dock = DockStyle.Right;
            cbvaitro.FormattingEnabled = true;
            cbvaitro.Location = new Point(53, 0);
            cbvaitro.Margin = new Padding(3, 4, 3, 4);
            cbvaitro.Name = "cbvaitro";
            cbvaitro.Size = new Size(316, 28);
            cbvaitro.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Left;
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 0;
            label9.Text = "Vai trò";
            // 
            // dgvAvailable
            // 
            dgvAvailable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailable.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvAvailable.Dock = DockStyle.Fill;
            dgvAvailable.Location = new Point(3, 100);
            dgvAvailable.Margin = new Padding(3, 4, 3, 4);
            dgvAvailable.Name = "dgvAvailable";
            dgvAvailable.ReadOnly = true;
            dgvAvailable.RowHeadersWidth = 51;
            dgvAvailable.Size = new Size(369, 507);
            dgvAvailable.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.HeaderText = "Tên người dùng";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "Vai trò";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.HeaderText = "Trạng thái";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.5184269F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72.481575F));
            tableLayoutPanel1.Controls.Add(cbrole, 1, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(txtusername, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtuserId, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 4);
            tableLayoutPanel1.Controls.Add(cbtype, 1, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 24.1758251F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 22.8571434F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 21.7582417F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 19.78022F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10.9890108F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.Size = new Size(467, 611);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // cbrole
            // 
            cbrole.Dock = DockStyle.Fill;
            cbrole.FormattingEnabled = true;
            cbrole.Items.AddRange(new object[] { "Sinh viên", "Giảng viên", "Thủ thư" });
            cbrole.Location = new Point(131, 292);
            cbrole.Margin = new Padding(3, 4, 3, 4);
            cbrole.Name = "cbrole";
            cbrole.Size = new Size(333, 28);
            cbrole.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 421);
            label4.Name = "label4";
            label4.Size = new Size(122, 121);
            label4.TabIndex = 6;
            label4.Text = "Trạng thái";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 288);
            label3.Name = "label3";
            label3.Size = new Size(122, 133);
            label3.TabIndex = 4;
            label3.Text = "Vai trò";
            // 
            // txtusername
            // 
            txtusername.Dock = DockStyle.Fill;
            txtusername.Location = new Point(131, 152);
            txtusername.Margin = new Padding(3, 4, 3, 4);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(333, 27);
            txtusername.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 148);
            label2.Name = "label2";
            label2.Size = new Size(122, 140);
            label2.TabIndex = 2;
            label2.Text = "Tên người dùng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(122, 148);
            label1.TabIndex = 0;
            label1.Text = "Mã người dùng";
            // 
            // txtuserId
            // 
            txtuserId.Dock = DockStyle.Fill;
            txtuserId.Location = new Point(131, 4);
            txtuserId.Margin = new Padding(3, 4, 3, 4);
            txtuserId.Name = "txtuserId";
            txtuserId.Size = new Size(333, 27);
            txtuserId.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0000076F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 23F));
            tableLayoutPanel3.Controls.Add(btndelete, 1, 0);
            tableLayoutPanel3.Controls.Add(btnchange, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Right;
            tableLayoutPanel3.Location = new Point(235, 546);
            tableLayoutPanel3.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(229, 61);
            tableLayoutPanel3.TabIndex = 8;
            // 
            // btndelete
            // 
            btndelete.Dock = DockStyle.Fill;
            btndelete.Location = new Point(117, 4);
            btndelete.Margin = new Padding(3, 4, 3, 4);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(109, 53);
            btndelete.TabIndex = 2;
            btndelete.Text = "Xoá";
            btndelete.UseVisualStyleBackColor = true;
            // 
            // btnchange
            // 
            btnchange.Dock = DockStyle.Fill;
            btnchange.Location = new Point(3, 4);
            btnchange.Margin = new Padding(3, 4, 3, 4);
            btnchange.Name = "btnchange";
            btnchange.Size = new Size(108, 53);
            btnchange.TabIndex = 1;
            btnchange.Text = "Sửa";
            btnchange.UseVisualStyleBackColor = true;
            // 
            // cbtype
            // 
            cbtype.Dock = DockStyle.Fill;
            cbtype.FormattingEnabled = true;
            cbtype.Items.AddRange(new object[] { "Hoạt động", "Dừng hoạt động" });
            cbtype.Location = new Point(131, 425);
            cbtype.Margin = new Padding(3, 4, 3, 4);
            cbtype.Name = "cbtype";
            cbtype.Size = new Size(333, 28);
            cbtype.TabIndex = 9;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(splitContainer2);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Margin = new Padding(3, 4, 3, 4);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3, 4, 3, 4);
            tabPage4.Size = new Size(853, 619);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "Thông báo";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(3, 4);
            splitContainer2.Margin = new Padding(3, 4, 3, 4);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(tableLayoutPanel4);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(tableLayoutPanel8);
            splitContainer2.Size = new Size(847, 611);
            splitContainer2.SplitterDistance = 375;
            splitContainer2.SplitterWidth = 5;
            splitContainer2.TabIndex = 4;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(panel2, 0, 0);
            tableLayoutPanel4.Controls.Add(panel3, 0, 1);
            tableLayoutPanel4.Controls.Add(dataGridView1, 0, 2);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 84F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel4.Size = new Size(375, 611);
            tableLayoutPanel4.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Controls.Add(button1);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label5);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 4);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(369, 40);
            panel2.TabIndex = 6;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Right;
            button1.Location = new Point(283, 0);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(86, 40);
            button1.TabIndex = 2;
            button1.Text = "Tìm";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Left;
            textBox1.Location = new Point(0, 0);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(297, 27);
            textBox1.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Left;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(comboBox1);
            panel3.Controls.Add(label6);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 52);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(369, 40);
            panel3.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.Dock = DockStyle.Right;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(53, 0);
            comboBox1.Margin = new Padding(3, 4, 3, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(316, 28);
            comboBox1.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Left;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 0;
            label6.Text = "Vai trò";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 100);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(369, 507);
            dataGridView1.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn2.HeaderText = "Tên người dùng";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn3.HeaderText = "Vai trò";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn4.HeaderText = "Trạng thái";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 2;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.6666689F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.3333359F));
            tableLayoutPanel8.Controls.Add(textBox4, 1, 3);
            tableLayoutPanel8.Controls.Add(textBox3, 1, 5);
            tableLayoutPanel8.Controls.Add(btnsend, 1, 6);
            tableLayoutPanel8.Controls.Add(label31, 0, 5);
            tableLayoutPanel8.Controls.Add(textBox2, 1, 4);
            tableLayoutPanel8.Controls.Add(label32, 0, 4);
            tableLayoutPanel8.Controls.Add(label33, 0, 3);
            tableLayoutPanel8.Controls.Add(textBox19, 1, 2);
            tableLayoutPanel8.Controls.Add(label34, 0, 2);
            tableLayoutPanel8.Controls.Add(textBox20, 1, 1);
            tableLayoutPanel8.Controls.Add(label35, 0, 1);
            tableLayoutPanel8.Controls.Add(txt, 1, 0);
            tableLayoutPanel8.Controls.Add(label36, 0, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(0, 0);
            tableLayoutPanel8.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 7;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel8.Size = new Size(467, 611);
            tableLayoutPanel8.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Dock = DockStyle.Fill;
            textBox4.Location = new Point(71, 265);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(393, 27);
            textBox4.TabIndex = 24;
            // 
            // textBox3
            // 
            textBox3.Dock = DockStyle.Fill;
            textBox3.Location = new Point(71, 439);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(393, 27);
            textBox3.TabIndex = 23;
            // 
            // btnsend
            // 
            btnsend.Dock = DockStyle.Right;
            btnsend.Location = new Point(358, 526);
            btnsend.Margin = new Padding(3, 4, 3, 4);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(106, 81);
            btnsend.TabIndex = 21;
            btnsend.Text = "Gửi";
            btnsend.UseVisualStyleBackColor = true;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Dock = DockStyle.Fill;
            label31.Location = new Point(3, 435);
            label31.Name = "label31";
            label31.Size = new Size(62, 87);
            label31.TabIndex = 18;
            label31.Text = "Thông tin gửi";
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(71, 352);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(393, 27);
            textBox2.TabIndex = 11;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Dock = DockStyle.Fill;
            label32.Location = new Point(3, 348);
            label32.Name = "label32";
            label32.Size = new Size(62, 87);
            label32.TabIndex = 10;
            label32.Text = "Tiêu đề gửi";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Dock = DockStyle.Fill;
            label33.Location = new Point(3, 261);
            label33.Name = "label33";
            label33.Size = new Size(62, 87);
            label33.TabIndex = 8;
            label33.Text = "Trạng thái";
            // 
            // textBox19
            // 
            textBox19.Dock = DockStyle.Fill;
            textBox19.Location = new Point(71, 178);
            textBox19.Margin = new Padding(3, 4, 3, 4);
            textBox19.Name = "textBox19";
            textBox19.ReadOnly = true;
            textBox19.Size = new Size(393, 27);
            textBox19.TabIndex = 7;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Dock = DockStyle.Fill;
            label34.Location = new Point(3, 174);
            label34.Name = "label34";
            label34.Size = new Size(62, 87);
            label34.TabIndex = 6;
            label34.Text = "Vai trò";
            // 
            // textBox20
            // 
            textBox20.Dock = DockStyle.Fill;
            textBox20.Location = new Point(71, 91);
            textBox20.Margin = new Padding(3, 4, 3, 4);
            textBox20.Name = "textBox20";
            textBox20.ReadOnly = true;
            textBox20.Size = new Size(393, 27);
            textBox20.TabIndex = 5;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Dock = DockStyle.Fill;
            label35.Location = new Point(3, 87);
            label35.Name = "label35";
            label35.Size = new Size(62, 87);
            label35.TabIndex = 4;
            label35.Text = "Tên người dùng";
            // 
            // txt
            // 
            txt.Dock = DockStyle.Fill;
            txt.Location = new Point(71, 4);
            txt.Margin = new Padding(3, 4, 3, 4);
            txt.Name = "txt";
            txt.ReadOnly = true;
            txt.Size = new Size(393, 27);
            txt.TabIndex = 3;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Dock = DockStyle.Fill;
            label36.Location = new Point(3, 0);
            label36.Name = "label36";
            label36.Size = new Size(62, 87);
            label36.TabIndex = 2;
            label36.Text = "Mã người dùng";
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(861, 652);
            Controls.Add(tabControl2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Admin";
            Text = "Admin";
            tabControl2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailable).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private SplitContainer splitContainer1;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel4;
        private Button button4;
        private Label label8;
        private Panel panel1;
        private ComboBox cbvaitro;
        private Label label9;
        private DataGridView dgvAvailable;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        
        private Button button10;
        private Button button11;
        private TextBox txtmnyc;
        private Label label22;
        private TextBox txttnyc;
        private Label label21;
        private Label label1;
        private TextBox txtuserId;
        private TabPage tabPage2;
        private SplitContainer splitContainer2;
        private Panel panel2;
        private Button button6;
        private TextBox textBox7;
        private ComboBox cbtype;
        private DataGridView dataGridView1;
        private ComboBox cbrole;
        private TableLayoutPanel tableLayoutPanel3;
        private TextBox textBox9;
        private TableLayoutPanel tableLayoutPanel7;
        private Button button12;
        private Button button13;
        private Button button14;
        private TextBox textBox8;
        private Label label3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TabControl tabControl2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TextBox textBox17;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private TextBox txtusername;
        private Label label4;
        private Button btndelete;
        private Button btnchange;
        private TableLayoutPanel tableLayoutPanel4;
        private Button button1;
        private TextBox textBox1;
        private Label label5;
        private Panel panel3;
        private ComboBox comboBox1;
        private Label label6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private TableLayoutPanel tableLayoutPanel8;
        private TextBox textBox3;
        private Button btnsend;
        private Label label31;
        private TextBox textBox2;
        private Label label32;
        private Label label33;
        private TextBox textBox19;
        private Label label34;
        private TextBox textBox20;
        private Label label35;
        private TextBox txt;
        private Label label36;
    }
}