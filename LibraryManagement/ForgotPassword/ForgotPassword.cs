using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagement
{
    public partial class ForgotPassword : Form
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        // ── SMTP settings ──────────────────────────────────────────
        // Replace with your own sender email and App Password.
        // For Gmail: enable 2FA then create an App Password at
        // https://myaccount.google.com/apppasswords
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string SenderEmail = "tahuuviet2006@gmail.com";      // ← change
        private const string SenderPassword = "jvny nwix bkeg tslh";       // ← change

        // ── OTP state ──────────────────────────────────────────────
        private string? _generatedOtp;
        private DateTime _otpSentTime;
        private readonly TimeSpan _otpExpiry = TimeSpan.FromSeconds(30);
        private readonly int _resendCooldownSeconds = 30;
        private System.Windows.Forms.Timer? _resendTimer;
        private int _resendCountdown;

        public ForgotPassword()
        {
            InitializeComponent();

            // Initial UI state
            Accountcombo.Enabled = false;
            otpTextBox.Enabled = false;
            OTPResendbtn.Enabled = false;
            Restorebtn.Enabled = false;

            // Wire up events
            Confirmbtn.Click += Confirmbtn_Click;
            OTPResendbtn.Click += OTPResendbtn_Click;
            Restorebtn.Click += Restorebtn_Click;
            otpTextBox.TextChanged += OtpTextBox_TextChanged;
        }

        // ════════════════════════════════════════════════════════════
        //  1. CONFIRM BUTTON – query accounts & send OTP
        // ════════════════════════════════════════════════════════════
        private void Confirmbtn_Click(object? sender, EventArgs e)
        {
            string email = recoveryemailtb.Text.Trim();

            // Validate email format
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ email hợp lệ.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                recoveryemailtb.Focus();
                return;
            }

            // Query accounts registered with this email
            var accounts = GetAccountsByEmail(email);

            if (accounts.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tài khoản nào với email này.",
                    "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Populate combo box: "username (Role)"
            Accountcombo.DataSource = null;
            Accountcombo.Items.Clear();
            Accountcombo.DataSource = accounts;
            Accountcombo.DisplayMember = "Display";
            Accountcombo.ValueMember = "Username";
            Accountcombo.Enabled = true;

            // Lock the email field so the user can't change it after confirming
            recoveryemailtb.Enabled = false;
            Confirmbtn.Enabled = false;

            // Generate and send OTP
            SendOtp(email);
        }

        // ════════════════════════════════════════════════════════════
        //  2. RESEND OTP BUTTON
        // ════════════════════════════════════════════════════════════
        private void OTPResendbtn_Click(object? sender, EventArgs e)
        {
            string email = recoveryemailtb.Text.Trim();
            if (string.IsNullOrWhiteSpace(email)) return;

            SendOtp(email);
        }

        // ════════════════════════════════════════════════════════════
        //  3. OTP TEXT CHANGED – auto-verify when 6 digits entered
        // ════════════════════════════════════════════════════════════
        private void OtpTextBox_TextChanged(object? sender, EventArgs e)
        {
            string enteredOtp = otpTextBox.Text.Trim();

            if (enteredOtp.Length != 6)
            {
                Restorebtn.Enabled = false;
                return;
            }

            // Verify OTP
            if (_generatedOtp == null)
            {
                Restorebtn.Enabled = false;
                return;
            }

            // Check expiry
            if (DateTime.Now - _otpSentTime > _otpExpiry)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại.",
                    "Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _generatedOtp = null;
                Restorebtn.Enabled = false;
                return;
            }

            // Compare OTP (constant-time comparison to prevent timing attacks)
            if (CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(enteredOtp),
                    Encoding.UTF8.GetBytes(_generatedOtp)))
            {
                Restorebtn.Enabled = true;
            }
            else
            {
                Restorebtn.Enabled = false;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  4. RESTORE BUTTON – open ChangePassword form
        // ════════════════════════════════════════════════════════════
        private void Restorebtn_Click(object? sender, EventArgs e)
        {
            if (Accountcombo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khôi phục.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Double-check OTP validity one more time
            if (_generatedOtp == null || DateTime.Now - _otpSentTime > _otpExpiry)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại.",
                    "Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Restorebtn.Enabled = false;
                return;
            }

            string selectedUsername = Accountcombo.SelectedValue.ToString()!;

            // Open ChangePassword form
            using (var changeForm = new ChangePassword(selectedUsername))
            {
                this.Hide();
                DialogResult result = changeForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.Close();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HELPER: Generate & send OTP
        // ════════════════════════════════════════════════════════════
        private void SendOtp(string recipientEmail)
        {
            try
            {
                // Generate a cryptographically secure 6-digit OTP
                _generatedOtp = GenerateSecureOtp();
                _otpSentTime = DateTime.Now;

                // Send email
                SendEmail(recipientEmail, _generatedOtp);

                // Enable the OTP text box
                otpTextBox.Enabled = true;
                otpTextBox.Text = "";
                otpTextBox.Focus();

                MessageBox.Show("Mã OTP đã được gửi đến email của bạn.\nMã có hiệu lực trong 5 phút.",
                    "Đã gửi OTP", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Start resend cooldown timer
                StartResendCooldown();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể gửi OTP:\n{ex.Message}",
                    "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _generatedOtp = null;
            }
        }

        private static string GenerateSecureOtp()
        {
            // Use cryptographic RNG for a 6-digit code
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }

        private static void SendEmail(string recipientEmail, string otp)
        {
            using var message = new MailMessage();
            message.From = new MailAddress(SenderEmail, "Library Management System");
            message.To.Add(recipientEmail);
            message.Subject = "Mã OTP khôi phục mật khẩu - Hệ thống thư viện";
            message.Body =
                $"Xin chào,\n\n" +
                $"Mã OTP của bạn là: {otp}\n\n" +
                $"Mã này có hiệu lực trong 30 giây.\n" +
                $"Nếu bạn không yêu cầu khôi phục mật khẩu, vui lòng bỏ qua email này.\n\n" +
                $"Trân trọng,\nHệ thống quản lí thư viện";
            message.IsBodyHtml = false;

            using var smtp = new SmtpClient(SmtpHost, SmtpPort);
            smtp.Credentials = new NetworkCredential(SenderEmail, SenderPassword);
            smtp.EnableSsl = true;
            smtp.Timeout = 15000; // 15 seconds
            smtp.Send(message);
        }

        // ════════════════════════════════════════════════════════════
        //  HELPER: Resend cooldown timer
        // ════════════════════════════════════════════════════════════
        private void StartResendCooldown()
        {
            OTPResendbtn.Enabled = false;
            _resendCountdown = _resendCooldownSeconds;
            OTPResendbtn.Text = $"Gửi lại ({_resendCountdown}s)";

            _resendTimer?.Stop();
            _resendTimer?.Dispose();

            _resendTimer = new System.Windows.Forms.Timer();
            _resendTimer.Interval = 1000; // 1 second tick
            _resendTimer.Tick += (s, e) =>
            {
                _resendCountdown--;

                if (_resendCountdown <= 0)
                {
                    _resendTimer.Stop();
                    OTPResendbtn.Enabled = true;
                    OTPResendbtn.Text = "Gửi lại OTP";
                }
                else
                {
                    OTPResendbtn.Text = $"Gửi lại ({_resendCountdown}s)";
                }
            };
            _resendTimer.Start();
        }

        // ════════════════════════════════════════════════════════════
        //  HELPER: Query accounts by email
        // ════════════════════════════════════════════════════════════
        private List<AccountItem> GetAccountsByEmail(string email)
        {
            var accounts = new List<AccountItem>();

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                const string query = @"
                    SELECT a.Username, r.RoleName
                    FROM Users u
                    INNER JOIN Accounts a ON u.Username = a.Username
                    INNER JOIN Roles r ON a.RoleID = r.RoleID
                    WHERE u.Email = @Email AND a.Status = 'Active'";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string username = reader.GetString(0);
                    string role = reader.GetString(1);
                    accounts.Add(new AccountItem(username, role));
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi truy vấn cơ sở dữ liệu:\n{ex.Message}",
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return accounts;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _resendTimer?.Stop();
                _resendTimer?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Helper class used as ComboBox data source item.
    /// </summary>
    internal class AccountItem
    {
        public string Username { get; }
        public string Role { get; }
        public string Display => $"{Username} ({Role})";

        public AccountItem(string username, string role)
        {
            Username = username;
            Role = role;
        }

        public override string ToString() => Display;
    }
}
