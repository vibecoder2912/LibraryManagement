namespace LibraryManagement
{
    partial class ForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPassword));
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            recoveryemailtb = new TextBox();
            label4 = new Label();
            Accountcombo = new ComboBox();
            Restorebtn = new Button();
            OTPResendbtn = new Button();
            otpTextBox = new TextBox();
            label5 = new Label();
            Confirmbtn = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(260, 136);
            label2.Name = "label2";
            label2.Size = new Size(283, 35);
            label2.TabIndex = 3;
            label2.Text = "Trường đại học Thủy Lợi";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(118, 35);
            label1.Name = "label1";
            label1.Size = new Size(590, 67);
            label1.TabIndex = 2;
            label1.Text = "Hệ thống quản lí thư viện";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(99, 205);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 4;
            label3.Text = "Nhập email";
            // 
            // recoveryemailtb
            // 
            recoveryemailtb.Location = new Point(208, 198);
            recoveryemailtb.Name = "recoveryemailtb";
            recoveryemailtb.Size = new Size(302, 27);
            recoveryemailtb.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(78, 243);
            label4.Name = "label4";
            label4.Size = new Size(176, 20);
            label4.TabIndex = 6;
            label4.Text = "Chọn tài khoản khôi phục";
            // 
            // Accountcombo
            // 
            Accountcombo.FormattingEnabled = true;
            Accountcombo.Location = new Point(260, 240);
            Accountcombo.Name = "Accountcombo";
            Accountcombo.Size = new Size(151, 28);
            Accountcombo.TabIndex = 7;
            // 
            // Restorebtn
            // 
            Restorebtn.Location = new Point(562, 203);
            Restorebtn.Name = "Restorebtn";
            Restorebtn.Size = new Size(159, 78);
            Restorebtn.TabIndex = 8;
            Restorebtn.Text = "Khôi phục";
            Restorebtn.UseVisualStyleBackColor = true;
            // 
            // OTPResendbtn
            // 
            OTPResendbtn.Location = new Point(358, 280);
            OTPResendbtn.Name = "OTPResendbtn";
            OTPResendbtn.Size = new Size(101, 32);
            OTPResendbtn.TabIndex = 16;
            OTPResendbtn.Text = "Gửi lại OTP";
            OTPResendbtn.UseVisualStyleBackColor = true;
            // 
            // otpTextBox
            // 
            otpTextBox.Location = new Point(208, 283);
            otpTextBox.Name = "otpTextBox";
            otpTextBox.Size = new Size(116, 27);
            otpTextBox.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(104, 286);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 14;
            label5.Text = "Nhập OTP";
            // 
            // Confirmbtn
            // 
            Confirmbtn.Location = new Point(443, 239);
            Confirmbtn.Name = "Confirmbtn";
            Confirmbtn.Size = new Size(100, 28);
            Confirmbtn.TabIndex = 17;
            Confirmbtn.Text = "Xác nhận";
            Confirmbtn.UseVisualStyleBackColor = true;
            // 
            // ForgotPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(Confirmbtn);
            Controls.Add(OTPResendbtn);
            Controls.Add(otpTextBox);
            Controls.Add(label5);
            Controls.Add(Restorebtn);
            Controls.Add(Accountcombo);
            Controls.Add(label4);
            Controls.Add(recoveryemailtb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ForgotPassword";
            Text = "ForgotPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox recoveryemailtb;
        private Label label4;
        private ComboBox Accountcombo;
        private Button Restorebtn;
        private Button OTPResendbtn;
        private TextBox otpTextBox;
        private Label label5;
        private Button Confirmbtn;
    }
}