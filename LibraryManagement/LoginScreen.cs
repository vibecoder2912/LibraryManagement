using LibraryManagement.Main_Forms;
using Microsoft.Data.SqlClient;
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
        // Cập nhật chuỗi kết nối này để khớp với phiên bản SQL Server của bạn
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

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

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = usernametb.Text.Trim();
            string password = passtb.Text;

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

            // --- Xác thực cơ sở dữ liệu ---
            try
            {
                using SqlConnection conn = new SqlConnection(ConnectionString);
                conn.Open();

                // Sử dụng stored procedure thay vì inline SQL
                using SqlCommand cmd = new SqlCommand("sp_Login", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    // Không tìm thấy tên đăng nhập – sử dụng thông báo chung để tránh liệt kê tên đăng nhập
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string storedPassword = reader.GetString(reader.GetOrdinal("Password"));
                string status = reader.GetString(reader.GetOrdinal("Status"));
                string roleName = reader.GetString(reader.GetOrdinal("RoleName"));

                // Kiểm tra xem tài khoản có bị khóa không
                if (status == "Locked")
                {
                    MessageBox.Show("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.",
                        "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác minh mật khẩu (hiện tại so sánh văn bản thuần túy; thay thế bằng kiểm tra băm sau)
                if (storedPassword != password)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --- Đăng nhập thành công ---
                MessageBox.Show("Đăng nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ẩn form đăng nhập và hiển thị form phù hợp dựa trên vai trò
                this.Hide();
                Form mainForm = roleName switch
                {
                    "Student" => new Student(username),
                    "Lecturer" => new Lecturer(username),
                    "Librarian" => new Librarian(username),
                    _ => throw new InvalidOperationException($"Không rõ người dùng: {roleName}")
                };
                mainForm.FormClosed += (s, args) => this.Close(); // Đóng form đăng nhập khi form chính đóng
                mainForm.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu:\n{ex.Message}", "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
