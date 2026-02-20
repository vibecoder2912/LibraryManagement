namespace LibraryManagement
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            label1 = new Label();
            label2 = new Label();
            passtb = new TextBox();
            Revealbtn1 = new Button();
            usernametb = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            passtbagain = new TextBox();
            Revealbtn2 = new Button();
            label6 = new Label();
            emailtb = new TextBox();
            HaveAcclb = new LinkLabel();
            label7 = new Label();
            buttonRegister = new Button();
            rolecombo = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(101, 32);
            label1.Name = "label1";
            label1.Size = new Size(590, 67);
            label1.TabIndex = 1;
            label1.Text = "Hệ thống quản lí thư viện";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(244, 132);
            label2.Name = "label2";
            label2.Size = new Size(283, 35);
            label2.TabIndex = 2;
            label2.Text = "Trường đại học Thủy Lợi";
            // 
            // passtb
            // 
            passtb.Anchor = AnchorStyles.None;
            passtb.Location = new Point(210, 277);
            passtb.Name = "passtb";
            passtb.Size = new Size(331, 27);
            passtb.TabIndex = 10;
            // 
            // Revealbtn1
            // 
            Revealbtn1.Anchor = AnchorStyles.None;
            Revealbtn1.BackgroundImage = (Image)resources.GetObject("Revealbtn1.BackgroundImage");
            Revealbtn1.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn1.Location = new Point(547, 272);
            Revealbtn1.Name = "Revealbtn1";
            Revealbtn1.Size = new Size(37, 32);
            Revealbtn1.TabIndex = 13;
            Revealbtn1.TabStop = false;
            Revealbtn1.UseVisualStyleBackColor = true;
            Revealbtn1.Click += Revealbtn1_Click;
            // 
            // usernametb
            // 
            usernametb.Anchor = AnchorStyles.None;
            usernametb.Location = new Point(210, 237);
            usernametb.Name = "usernametb";
            usernametb.Size = new Size(331, 27);
            usernametb.TabIndex = 9;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(103, 280);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 12;
            label4.Text = "Mật khẩu";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(86, 240);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 11;
            label3.Text = "Tên đăng nhập";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(74, 313);
            label5.Name = "label5";
            label5.Size = new Size(130, 20);
            label5.TabIndex = 14;
            label5.Text = "Nhập lại mật khẩu";
            // 
            // passtbagain
            // 
            passtbagain.Anchor = AnchorStyles.None;
            passtbagain.Location = new Point(210, 313);
            passtbagain.Name = "passtbagain";
            passtbagain.Size = new Size(331, 27);
            passtbagain.TabIndex = 15;
            // 
            // Revealbtn2
            // 
            Revealbtn2.Anchor = AnchorStyles.None;
            Revealbtn2.BackgroundImage = (Image)resources.GetObject("Revealbtn2.BackgroundImage");
            Revealbtn2.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn2.Location = new Point(547, 313);
            Revealbtn2.Name = "Revealbtn2";
            Revealbtn2.Size = new Size(37, 32);
            Revealbtn2.TabIndex = 16;
            Revealbtn2.TabStop = false;
            Revealbtn2.UseVisualStyleBackColor = true;
            Revealbtn2.Click += Revealbtn2_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(103, 352);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 17;
            label6.Text = "Email";
            // 
            // emailtb
            // 
            emailtb.Anchor = AnchorStyles.None;
            emailtb.Location = new Point(210, 352);
            emailtb.Name = "emailtb";
            emailtb.Size = new Size(331, 27);
            emailtb.TabIndex = 18;
            // 
            // HaveAcclb
            // 
            HaveAcclb.AutoSize = true;
            HaveAcclb.Location = new Point(84, 421);
            HaveAcclb.Name = "HaveAcclb";
            HaveAcclb.Size = new Size(120, 20);
            HaveAcclb.TabIndex = 20;
            HaveAcclb.TabStop = true;
            HaveAcclb.Text = "Đã có tài khoản?";
            HaveAcclb.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(86, 388);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 21;
            label7.Text = "Bạn là ai?";
            // 
            // buttonRegister
            // 
            buttonRegister.Anchor = AnchorStyles.None;
            buttonRegister.BackColor = Color.White;
            buttonRegister.Font = new Font("Segoe UI", 15F);
            buttonRegister.Location = new Point(590, 262);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(157, 83);
            buttonRegister.TabIndex = 23;
            buttonRegister.Text = "Đăng ký";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += RegisterButton_Click;
            // 
            // rolecombo
            // 
            rolecombo.FormattingEnabled = true;
            rolecombo.Items.AddRange(new object[] { "Sinh viên", "Giảng viên", "Thủ thư" });
            rolecombo.Location = new Point(210, 385);
            rolecombo.Name = "rolecombo";
            rolecombo.Size = new Size(151, 28);
            rolecombo.TabIndex = 22;
            // 
            // RegisterForm
            // 
            AcceptButton = buttonRegister;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(782, 553);
            Controls.Add(buttonRegister);
            Controls.Add(rolecombo);
            Controls.Add(label7);
            Controls.Add(HaveAcclb);
            Controls.Add(emailtb);
            Controls.Add(label6);
            Controls.Add(Revealbtn2);
            Controls.Add(passtbagain);
            Controls.Add(label5);
            Controls.Add(passtb);
            Controls.Add(Revealbtn1);
            Controls.Add(usernametb);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox passtb;
        private Button Revealbtn1;
        private TextBox usernametb;
        private Label label4;
        private Label label3;
        private Label label5;
        private TextBox passtbagain;
        private Button Revealbtn2;
        private Label label6;
        private TextBox emailtb;
        private LinkLabel HaveAcclb;
        private Label label7;
        private ComboBox rolecombo;
        private Button buttonRegister; // Add Register Button Definition
    }
}