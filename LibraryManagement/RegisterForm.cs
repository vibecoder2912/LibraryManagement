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
            // 1. Get form values
            string username = usernametb.Text.Trim();
            string password = passtb.Text;
            string confirmPassword = passtbagain.Text;
            string email = emailtb.Text.Trim();
            string? phone = null; // Phone is optional
            string? role = rolecombo.SelectedItem?.ToString();

            // 2. Validate inputs
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng điền tất cả các trường bắt buộc (Tên đăng nhập, Mật khẩu, Email).", "Lỗi nhập liệu", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu không khớp.", "Lỗi nhập liệu", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.", "Lỗi nhập liệu", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi nhập liệu", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Map Vietnamese role names to English database names
            string dbRoleName = role switch
            {
                "Sinh viên" => "Student",
                "Giảng viên" => "Lecturer",
                "Thủ thư" => "Librarian",
                _ => "Student"
            };

            // 4. Call API to register (USING USERNAME AS FULLNAME - THIS IS INTENTIONAL)
            var registerBtn = sender as Button;
            try
            {
                if (registerBtn != null)
                {
                    registerBtn.Enabled = false;
                    registerBtn.Text = "Đang đăng ký...";
                }

                Console.WriteLine($"\n{'='*60}");
                Console.WriteLine($"[REGISTER] Starting registration for user: {username}");
                Console.WriteLine($"[REGISTER] Email: {email}");
                Console.WriteLine($"[REGISTER] Role: {dbRoleName}");
                Console.WriteLine($"[REGISTER] FullName: {username}");

                var apiClient = new Services.ApiClient();
                var result = await apiClient.RegisterAsync(username, password, username, email, phone, dbRoleName);

                Console.WriteLine($"[REGISTER] API Response Success: {result.Success}");
                Console.WriteLine($"[REGISTER] API Response Message: {result.Message}");
                Console.WriteLine($"{'='*60}\n");

                if (!result.Success)
                {
                    // SHOW DETAILED ERROR TO USER
                    var errorMsg = $"Đăng ký thất bại\n\n" +
                                   $"Lỗi:\n{result.Message}\n\n" +
                                   $"Các nguyên nhân có thể:\n" +
                                   $"1. Tên đăng nhập đã tồn tại\n" +
                                   $"2. Định dạng email không hợp lệ\n" +
                                   $"3. Lỗi kết nối mạng\n" +
                                   $"4. Lỗi máy chủ - kiểm tra nhật ký";

                    MessageBox.Show(errorMsg, "Đăng ký thất bại", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập bằng thông tin của bạn.", "Thành công", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                OnRegistrationSuccess(username);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REGISTER] ❌ EXCEPTION: {ex.Message}");
                Console.WriteLine($"[REGISTER] ❌ STACK TRACE: {ex.StackTrace}");
                MessageBox.Show($"Lỗi đăng ký:\n\n{ex.Message}\n\n" +
                               $"Vui lòng kiểm tra kết nối mạng của bạn và thử lại.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (registerBtn != null)
                {
                    registerBtn.Enabled = true;
                    registerBtn.Text = "Đăng ký";
                }
            }
        }
    }
}
