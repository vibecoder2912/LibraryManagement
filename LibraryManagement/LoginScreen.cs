using LibraryManagement.Main_Forms;
using LibraryManagement.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class LoginScreen : Form
    {
        // Static reference to the main LoginScreen to prevent app exit on logout
        private static LoginScreen? _mainInstance = null;
        private DiagnosticLogger _logger = new("LoginScreen.log");
        
        public LoginScreen()
        {
            InitializeComponent();
            
            // Set this as the main instance for logout navigation
            if (_mainInstance == null)
            {
                _mainInstance = this;
            }

            // === DIAGNOSTIC: Log startup configuration ===
            Console.WriteLine($"\n{'='*70}");
            Console.WriteLine($"[STARTUP] LibraryManagement WinForms Application");
            Console.WriteLine($"  - AppConfig.ApiBaseUrl: {AppConfig.ApiBaseUrl}");
            Console.WriteLine($"  - ApiTimeout: {AppConfig.ApiTimeout}s");
            Console.WriteLine($"  - EnableLogging: {AppConfig.ApiLoggingEnabled}");
            Console.WriteLine($"  - Log File: {Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LibraryManagement", "LibraryManagement.log")}");
            Console.WriteLine($"{'='*70}\n");

            // Thiết lập nút hiển thị với hình ảnh
            Revealbtn.Text = "";
            Revealbtn.Size = new Size(30, 30);
            Revealbtn.FlatStyle = FlatStyle.Flat;
            Revealbtn.FlatAppearance.BorderSize = 0;
            Revealbtn.BackgroundImageLayout = ImageLayout.Zoom;

            // Bắt đầu với mật khẩu bị ẩn, hiển thị biểu tượng con mắt
            Revealbtn.BackgroundImage = Properties.Resources.Eye;
            passtb.UseSystemPasswordChar = true;
        }

        private void Revealbtn_Click(object sender, EventArgs e)
        {
            // Chuyển đổi hiển thị mật khẩu
            passtb.UseSystemPasswordChar = !passtb.UseSystemPasswordChar;

            // Chuyển đổi giữa hình ảnh eye và eye_off
            Revealbtn.BackgroundImage = passtb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // mật khẩu bị ẩn - hiển thị eye
                : Properties.Resources.Eye_off;  // mật khẩu hiển thị - hiển thị eye_off
        }

        private async void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = usernametb.Text.Trim();
            string password = passtb.Text;

            // --- Validate input ---
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernametb.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passtb.Focus();
                return;
            }

            // --- Authenticate via API ---
            Loginbtn.Enabled = false;
            Loginbtn.Text = "Đang xác thực...";

            try
            {
                Console.WriteLine($"\n{'='*60}");
                Console.WriteLine($"[LOGIN] Starting login for user: {username}");
                Console.WriteLine($"[LOGIN] API Base URL: {AppConfig.ApiBaseUrl}");
                Console.WriteLine($"[LOGIN] Request Timeout: {AppConfig.ApiTimeout}s");

                var apiClient = new Services.ApiClient();
                var result = await apiClient.LoginAsync(username, password);

                Console.WriteLine($"[LOGIN] API Response Success: {result.Success}");
                Console.WriteLine($"[LOGIN] Response Message: {result.Message}");
                Console.WriteLine($"{'='*60}\n");

                if (!result.Success || result.Data == null)
                {
                    // SHOW DETAILED ERROR TO USER
                    var errorMsg = $"Đăng nhập thất bại\n\n" +
                                   $"Lỗi:\n{result.Message}\n\n" +
                                   $"Khắc phục sự cố:\n" +
                                   $"1. Kiểm tra tên đăng nhập và mật khẩu\n" +
                                   $"2. Xác minh kết nối mạng\n" +
                                   $"3. Kiểm tra trạng thái Azure App Service\n" +
                                   $"4. Tìm nhật ký chẩn đoán trong:\n" +
                                   $"   {Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LibraryManagement", "LibraryManagement.log")}";

                    MessageBox.Show(errorMsg, "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var loginResponse = result.Data;

                // Save token and user info
                AppConfig.JwtToken = loginResponse.Token;
                AppConfig.RefreshToken = loginResponse.RefreshToken;
                AppConfig.CurrentUserId = loginResponse.User.UserID;
                AppConfig.CurrentUsername = loginResponse.User.Username;
                AppConfig.CurrentRoleName = loginResponse.User.RoleName ?? "Unknown";

                Console.WriteLine($"[LOGIN] ✅ Login successful!");
                Console.WriteLine($"[LOGIN] User ID: {loginResponse.User.UserID}, Role: {loginResponse.User.RoleName}");

                // Login successful
                MessageBox.Show("Đăng nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Hide login form and show role-specific form
                this.Hide();
                Form mainForm = (loginResponse.User.RoleName ?? "Unknown") switch
                {
                    "Student" => new Student(username),
                    "Lecturer" => new Lecturer(username),
                    "Librarian" => new Librarian(username),
                    "Admin" => new Admin(username),
                    _ => throw new InvalidOperationException($"Vai trò không xác định: {loginResponse.User.RoleName}")
                };
                mainForm.FormClosed += (s, args) =>
                {
                    // When role form closes, don't close LoginScreen - instead show it again for next login
                    AppConfig.ClearAuthentication();
                    
                    // Clear login fields
                    usernametb.Clear();
                    passtb.Clear();
                    
                    // Show LoginScreen again
                    this.Show();
                    this.BringToFront();
                    usernametb.Focus();
                    
                    _logger.Log("[LoginScreen] Role form closed - showing login form again");
                };
                mainForm.Show();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LOGIN] ❌ UNHANDLED EXCEPTION: {ex.Message}");
                Console.WriteLine($"[LOGIN] Stack Trace: {ex.StackTrace}");
                
                MessageBox.Show($"Lỗi đăng nhập:\n\n{ex.Message}\n\n" +
                               $"Vui lòng liên hệ hỗ trợ nếu sự cố này tiếp tục.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Loginbtn.Enabled = true;
                Loginbtn.Text = "Đăng nhập";
            }
        }

        private void Exit(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Hiển thị form đăng ký dưới dạng hộp thoại modal
            using (var registerForm = new RegisterForm())
            {
                DialogResult result = registerForm.ShowDialog(this);

                // Xóa trường mật khẩu để bảo mật
                passtb.Clear();

                // Nếu người dùng đăng ký thành công, tùy chọn điền sẵn tên đăng nhập
                if (result == DialogResult.OK)
                {
                    // Tùy chọn: usernametb.Text = registerForm.RegisteredUsername;
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Trả lại tiêu điểm cho trường tên đăng nhập
            usernametb.Focus();
        }

        private void forgetpasslb_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var forgotForm = new ForgotPassword())
            {
                forgotForm.ShowDialog(this);
            }
        }

        
    }
}
