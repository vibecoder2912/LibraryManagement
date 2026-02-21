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

        // ── Cài đặt SMTP ──────────────────────────────────────────
        // Thay thế bằng email người gửi và Mật khẩu ứng dụng của riêng bạn.
        // Đối với Gmail: bật 2FA sau đó tạo Mật khẩu ứng dụng tại
        // https://myaccount.google.com/apppasswords
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string SenderEmail = "tahuuviet2006@gmail.com";      // ← thay đổi
        private const string SenderPassword = "jvny nwix bkeg tslh";       // ← thay đổi

        // ── Trạng thái OTP ──────────────────────────────────────────────
        private string? _generatedOtp;
        private DateTime _otpSentTime;
        private readonly TimeSpan _otpExpiry = TimeSpan.FromSeconds(120);
        private readonly int _resendCooldownSeconds = 30;
        private System.Windows.Forms.Timer? _resendTimer;
        private int _resendCountdown;

        public ForgotPassword()
        {
            InitializeComponent();

            // Trạng thái giao diện người dùng ban đầu
            Accountcombo.Enabled = false;
            otpTextBox.Enabled = false;
            OTPResendbtn.Enabled = false;
            Restorebtn.Enabled = false;

            // Gắn các sự kiện
            Confirmbtn.Click += Confirmbtn_Click;
            OTPResendbtn.Click += OTPResendbtn_Click;
            Restorebtn.Click += Restorebtn_Click;
            otpTextBox.TextChanged += OtpTextBox_TextChanged;
        }

        // ════════════════════════════════════════════════════════════
        //  1. NÚT XÁC NHẬN – truy vấn tài khoản & gửi OTP
        // ════════════════════════════════════════════════════════════
        private void Confirmbtn_Click(object? sender, EventArgs e)
        {
            string email = recoveryemailtb.Text.Trim();

            // Xác thực định dạng email
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ email hợp lệ.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                recoveryemailtb.Focus();
                return;
            }

            // Truy vấn các tài khoản đã đăng ký với email này
            var accounts = GetAccountsByEmail(email);

            if (accounts.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tài khoản nào với email này.",
                    "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Điền vào combo box: "username (Role)"
            Accountcombo.DataSource = null;
            Accountcombo.Items.Clear();
            Accountcombo.DataSource = accounts;
            Accountcombo.DisplayMember = "Display";
            Accountcombo.ValueMember = "Username";
            Accountcombo.Enabled = true;

            // Khóa trường email để người dùng không thể thay đổi sau khi xác nhận
            recoveryemailtb.Enabled = false;
            Confirmbtn.Enabled = false;

            // Tạo và gửi OTP
            SendOtp(email);
        }

        // ════════════════════════════════════════════════════════════
        //  2. NÚT GỬI LẠI OTP
        // ════════════════════════════════════════════════════════════
        private void OTPResendbtn_Click(object? sender, EventArgs e)
        {
            string email = recoveryemailtb.Text.Trim();
            if (string.IsNullOrWhiteSpace(email)) return;

            SendOtp(email);
        }

        // ════════════════════════════════════════════════════════════
        //  3. VĂN BẢN OTP THAY ĐỔI – tự động xác minh khi nhập 6 chữ số
        // ════════════════════════════════════════════════════════════
        private void OtpTextBox_TextChanged(object? sender, EventArgs e)
        {
            string enteredOtp = otpTextBox.Text.Trim();

            if (enteredOtp.Length != 6)
            {
                Restorebtn.Enabled = false;
                return;
            }

            // Xác minh OTP
            if (_generatedOtp == null)
            {
                Restorebtn.Enabled = false;
                return;
            }

            // Kiểm tra hết hạn
            if (DateTime.Now - _otpSentTime > _otpExpiry)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại.",
                    "Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _generatedOtp = null;
                Restorebtn.Enabled = false;
                return;
            }

            // So sánh OTP (so sánh thời gian không đổi để ngăn chặn các cuộc tấn công định thời)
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
        //  4. NÚT KHÔI PHỤC – mở form ChangePassword
        // ════════════════════════════════════════════════════════════
        private void Restorebtn_Click(object? sender, EventArgs e)
        {
            if (Accountcombo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khôi phục.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra lại tính hợp lệ của OTP một lần nữa
            if (_generatedOtp == null || DateTime.Now - _otpSentTime > _otpExpiry)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại.",
                    "Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Restorebtn.Enabled = false;
                return;
            }

            string selectedUsername = Accountcombo.SelectedValue.ToString()!;

            // Mở form ChangePassword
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
        //  HÀM HỖ TRỢ: Tạo & gửi OTP
        // ════════════════════════════════════════════════════════════
        private void SendOtp(string recipientEmail)
        {
            try
            {
                // Tạo OTP 6 chữ số an toàn về mặt mật mã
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
                $"Mã này có hiệu lực trong 2 phút.\n" +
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

                using var cmd = new SqlCommand("sp_GetAccountsByEmail", conn);
                cmd.CommandType = CommandType.StoredProcedure;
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
