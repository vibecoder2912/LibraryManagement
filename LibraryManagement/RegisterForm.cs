using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class RegisterForm : Form
    {
        public string? RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();

            // Thiết lập nút hiển thị 1
            Revealbtn1.Text = "";
            Revealbtn1.Size = new Size(30, 30);
            Revealbtn1.FlatStyle = FlatStyle.Flat;
            Revealbtn1.FlatAppearance.BorderSize = 0;
            Revealbtn1.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn1.BackgroundImage = Properties.Resources.Eye;

            // Thiết lập nút hiển thị 2 (cho xác nhận mật khẩu)
            Revealbtn2.Text = "";
            Revealbtn2.Size = new Size(30, 30);
            Revealbtn2.FlatStyle = FlatStyle.Flat;
            Revealbtn2.FlatAppearance.BorderSize = 0;
            Revealbtn2.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn2.BackgroundImage = Properties.Resources.Eye;

            passtb.UseSystemPasswordChar = true;
            passtbagain.UseSystemPasswordChar = true; // UseSystemPasswordChar cho xác nhận mật khẩu
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Đóng form đăng ký và quay lại màn hình đăng nhập
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void Revealbtn1_Click(object sender, EventArgs e)
        {
            // Chuyển đổi hiển thị mật khẩu
            passtb.UseSystemPasswordChar = !passtb.UseSystemPasswordChar;

            // Chuyển đổi giữa hình ảnh eye và eye_off
            Revealbtn1.BackgroundImage = passtb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // mật khẩu bị ẩn - hiển thị eye
                : Properties.Resources.Eye_off;  // mật khẩu hiển thị - hiển thị eye_off
        }

        private void Revealbtn2_Click(object sender, EventArgs e)
        {
            // Chuyển đổi hiển thị xác nhận mật khẩu
            passtbagain.UseSystemPasswordChar = !passtbagain.UseSystemPasswordChar;

            // Chuyển đổi giữa hình ảnh eye và eye_off
            Revealbtn2.BackgroundImage = passtbagain.UseSystemPasswordChar
                ? Properties.Resources.Eye
                : Properties.Resources.Eye_off;
        }

        // Gọi phương thức này khi đăng ký thành công (ví dụ: từ sự kiện click nút Đăng ký)
        private void OnRegistrationSuccess(string username)
        {
            RegisteredUsername = username;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public async void RegisterButton_Click(object sender, EventArgs e)
        {
            // 1. Lấy giá trị
            string username = usernametb.Text.Trim();
            string password = REMOVED;
            string confirmPassword = passtbagain.Text;
            string email = emailtb.Text.Trim();
            string? role = rolecombo.SelectedItem?.ToString(); // "Sinh viên", "Giảng viên", "Thủ thư"

            // 2. Xác thực
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng điền đầy đủ các trường bắt buộc (Tên đăng nhập, Mật khẩu, Email).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Ánh xạ tên vai trò tiếng Việt sang RoleNames trong DB tiếng Anh
            string dbRoleName = role switch
            {
                "Sinh viên" => "Student",
                "Giảng viên" => "Lecturer",
                "Thủ thư" => "Librarian",
                _ => "Student"
            };

            // 4. Gọi API đăng ký
            try
            {
                var registerBtn = sender as Button;
                if (registerBtn != null)
                {
                    registerBtn.Enabled = false;
                    registerBtn.Text = "Đang đăng ký...";
                }

                var apiClient = new Services.ApiClient();
                var result = await apiClient.RegisterAsync(username, password, username, email, null, dbRoleName);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnRegistrationSuccess(username);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                var registerBtn = sender as Button;
                if (registerBtn != null)
                {
                    registerBtn.Enabled = true;
                    registerBtn.Text = "Đăng ký";
                }
            }
        }
    }
}
