namespace LibraryManagement.ForgotPassword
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
            OTPResendbtn = new Button();
            textBox2 = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // OTPResendbtn
            // 
            OTPResendbtn.Location = new Point(380, 282);
            OTPResendbtn.Name = "OTPResendbtn";
            OTPResendbtn.Size = new Size(101, 32);
            OTPResendbtn.TabIndex = 13;
            OTPResendbtn.Text = "Gửi lại OTP";
            OTPResendbtn.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(230, 285);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(116, 27);
            textBox2.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(126, 288);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 11;
            label5.Text = "Nhập OTP";
            // 
            // ChangePassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(OTPResendbtn);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Name = "ChangePassword";
            Text = "ChangePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button OTPResendbtn;
        private TextBox textBox2;
        private Label label5;
    }
}