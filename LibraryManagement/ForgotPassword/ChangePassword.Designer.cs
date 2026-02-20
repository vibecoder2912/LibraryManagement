namespace LibraryManagement
{
    partial class ChangePassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangePassword));
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            newpasstb = new TextBox();
            newpassconfirmtb = new TextBox();
            Verifybtn = new Button();
            Revealbtn1 = new Button();
            Revealbtn2 = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(255, 123);
            label2.Name = "label2";
            label2.Size = new Size(283, 35);
            label2.TabIndex = 5;
            label2.Text = "Trường đại học Thủy Lợi";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(108, 25);
            label1.Name = "label1";
            label1.Size = new Size(590, 67);
            label1.TabIndex = 4;
            label1.Text = "Hệ thống quản lí thư viện";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(97, 188);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 6;
            label3.Text = "Mật khẩu mới";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(70, 228);
            label4.Name = "label4";
            label4.Size = new Size(160, 20);
            label4.TabIndex = 7;
            label4.Text = "Nhập lại mật khẩu mới";
            // 
            // newpasstb
            // 
            newpasstb.Location = new Point(245, 181);
            newpasstb.Name = "newpasstb";
            newpasstb.Size = new Size(269, 27);
            newpasstb.TabIndex = 8;
            // 
            // newpassconfirmtb
            // 
            newpassconfirmtb.Location = new Point(245, 221);
            newpassconfirmtb.Name = "newpassconfirmtb";
            newpassconfirmtb.Size = new Size(269, 27);
            newpassconfirmtb.TabIndex = 9;
            // 
            // Verifybtn
            // 
            Verifybtn.Location = new Point(589, 181);
            Verifybtn.Name = "Verifybtn";
            Verifybtn.Size = new Size(147, 67);
            Verifybtn.TabIndex = 10;
            Verifybtn.Text = "Xác nhận";
            Verifybtn.UseVisualStyleBackColor = true;
            // 
            // Revealbtn1
            // 
            Revealbtn1.Anchor = AnchorStyles.None;
            Revealbtn1.BackgroundImageLayout = ImageLayout.Stretch;
            Revealbtn1.ForeColor = SystemColors.ControlText;
            Revealbtn1.Location = new Point(530, 176);
            Revealbtn1.Name = "Revealbtn1";
            Revealbtn1.Size = new Size(37, 32);
            Revealbtn1.TabIndex = 11;
            Revealbtn1.TabStop = false;
            Revealbtn1.UseVisualStyleBackColor = true;
            Revealbtn1.Click += Revealbtn1_Click;
            // 
            // Revealbtn2
            // 
            Revealbtn2.Anchor = AnchorStyles.None;
            Revealbtn2.BackgroundImageLayout = ImageLayout.Stretch;
            Revealbtn2.Location = new Point(530, 218);
            Revealbtn2.Name = "Revealbtn2";
            Revealbtn2.Size = new Size(37, 32);
            Revealbtn2.TabIndex = 12;
            Revealbtn2.TabStop = false;
            Revealbtn2.UseVisualStyleBackColor = true;
            Revealbtn2.Click += Revealbtn2_Click;
            // 
            // ChangePassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(Revealbtn2);
            Controls.Add(Revealbtn1);
            Controls.Add(Verifybtn);
            Controls.Add(newpassconfirmtb);
            Controls.Add(newpasstb);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ChangePassword";
            Text = "ChangePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private TextBox newpasstb;
        private TextBox newpassconfirmtb;
        private Button Verifybtn;
        private Button Revealbtn1;
        private Button Revealbtn2;
    }
}