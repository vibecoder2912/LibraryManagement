using LibraryManagement.Main_Forms;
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
        public LoginScreen()
        {
            InitializeComponent();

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
            string password = REMOVED;

            // --- Xác thực đầu vào ---
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernametb.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passtb.Focus();
                return;
            }

            // --- Xác thực qua API ---
            try
            {
                Loginbtn.Enabled = false;
                Loginbtn.Text = "Đang xác thực...";

                var apiClient = new Services.ApiClient();
                var result = await apiClient.LoginAsync(username, password);

                if (!result.Success || result.Data == null)
                {
                    MessageBox.Show(result.Message, "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var loginResponse = result.Data;
                
                // Lưu token và thông tin người dùng vào AppConfig
                AppConfig.JwtToken = loginResponse.Token;
                AppConfig.CurrentUserId = loginResponse.User.UserID;
                AppConfig.CurrentUsername = loginResponse.User.Username;
                AppConfig.CurrentRoleName = loginResponse.User.RoleName;

                // --- Đăng nhập thành công ---
                MessageBox.Show("Đăng nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ẩn form đăng nhập và hiển thị form phù hợp dựa trên vai trò
                this.Hide();
                Form mainForm = loginResponse.User.RoleName switch
                {
                    "Student" => new Student(username),
                    "Lecturer" => new Lecturer(username),
                    "Librarian" => new Librarian(username),
                    "Admin" => new Admin(username),
                    _ => throw new InvalidOperationException($"Không rõ người dùng: {loginResponse.User.RoleName}")
                };
                mainForm.FormClosed += (s, args) =>
                {
                    AppConfig.ClearAuthentication();
                    this.Close();
                };
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
