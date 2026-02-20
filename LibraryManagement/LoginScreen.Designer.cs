namespace LibraryManagement
{
    partial class LoginScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginScreen));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            usernametb = new TextBox();
            Loginbtn = new Button();
            checkBox1 = new CheckBox();
            Revealbtn = new Button();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            exitbtn = new Button();
            passtb = new TextBox();
            NoAcclb = new LinkLabel();
            Forgetpasslb = new LinkLabel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(99, 83);
            label1.Name = "label1";
            label1.Size = new Size(590, 67);
            label1.TabIndex = 0;
            label1.Text = "Hệ thống quản lí thư viện";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(241, 184);
            label2.Name = "label2";
            label2.Size = new Size(283, 35);
            label2.TabIndex = 1;
            label2.Text = "Trường đại học Thủy Lợi";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(69, 281);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 2;
            label3.Text = "Tên đăng nhập";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(86, 321);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 3;
            label4.Text = "Mật khẩu";
            // 
            // usernametb
            // 
            usernametb.Anchor = AnchorStyles.None;
            usernametb.Location = new Point(193, 278);
            usernametb.Name = "usernametb";
            usernametb.Size = new Size(331, 27);
            usernametb.TabIndex = 1;
            // 
            // Loginbtn
            // 
            Loginbtn.Anchor = AnchorStyles.None;
            Loginbtn.BackColor = Color.White;
            Loginbtn.Font = new Font("Segoe UI", 15F);
            Loginbtn.Location = new Point(573, 269);
            Loginbtn.Name = "Loginbtn";
            Loginbtn.Size = new Size(157, 83);
            Loginbtn.TabIndex = 6;
            Loginbtn.Text = "Đăng nhập";
            Loginbtn.UseVisualStyleBackColor = false;
            Loginbtn.Click += Loginbtn_Click;
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.None;
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = Color.White;
            checkBox1.Location = new Point(69, 368);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(194, 24);
            checkBox1.TabIndex = 7;
            checkBox1.TabStop = false;
            checkBox1.Text = "Lưu thông tin đăng nhập";
            checkBox1.UseVisualStyleBackColor = false;
            // 
            // Revealbtn
            // 
            Revealbtn.Anchor = AnchorStyles.None;
            Revealbtn.BackgroundImageLayout = ImageLayout.Stretch;
            Revealbtn.Location = new Point(530, 313);
            Revealbtn.Name = "Revealbtn";
            Revealbtn.Size = new Size(37, 32);
            Revealbtn.TabIndex = 8;
            Revealbtn.TabStop = false;
            Revealbtn.UseVisualStyleBackColor = true;
            Revealbtn.Click += Revealbtn_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(782, 28);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(60, 24);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(116, 26);
            toolStripMenuItem1.Text = "Exit";
            toolStripMenuItem1.Click += Exit;
            // 
            // exitbtn
            // 
            exitbtn.BackColor = Color.Transparent;
            exitbtn.Font = new Font("Segoe UI", 15F);
            exitbtn.Location = new Point(573, 216);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(157, 47);
            exitbtn.TabIndex = 10;
            exitbtn.TabStop = false;
            exitbtn.Text = "Thoát";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += Exit;
            // 
            // passtb
            // 
            passtb.Anchor = AnchorStyles.None;
            passtb.Location = new Point(193, 318);
            passtb.Name = "passtb";
            passtb.Size = new Size(331, 27);
            passtb.TabIndex = 2;
            // 
            // NoAcclb
            // 
            NoAcclb.AutoSize = true;
            NoAcclb.BackColor = SystemColors.Control;
            NoAcclb.Location = new Point(69, 407);
            NoAcclb.Name = "NoAcclb";
            NoAcclb.Size = new Size(135, 20);
            NoAcclb.TabIndex = 11;
            NoAcclb.TabStop = true;
            NoAcclb.Text = "Chưa có tài khoản?";
            NoAcclb.LinkClicked += linkLabel1_LinkClicked;
            // 
            // Forgetpasslb
            // 
            Forgetpasslb.AutoSize = true;
            Forgetpasslb.Location = new Point(69, 450);
            Forgetpasslb.Name = "Forgetpasslb";
            Forgetpasslb.Size = new Size(116, 20);
            Forgetpasslb.TabIndex = 12;
            Forgetpasslb.TabStop = true;
            Forgetpasslb.Text = "Quên mật khẩu?";
            Forgetpasslb.LinkClicked += forgetpasslb_LinkClicked;
            // 
            // LoginScreen
            // 
            AcceptButton = Loginbtn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            CancelButton = exitbtn;
            ClientSize = new Size(782, 553);
            Controls.Add(Forgetpasslb);
            Controls.Add(NoAcclb);
            Controls.Add(passtb);
            Controls.Add(exitbtn);
            Controls.Add(Revealbtn);
            Controls.Add(checkBox1);
            Controls.Add(Loginbtn);
            Controls.Add(usernametb);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginScreen";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox usernametb;
        private Button Loginbtn;
        private CheckBox checkBox1;
        private Button Revealbtn;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private Button exitbtn;
        private TextBox passtb;
        private LinkLabel NoAcclb;
        private LinkLabel Forgetpasslb;
    }
}