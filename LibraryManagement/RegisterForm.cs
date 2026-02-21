using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagement
{
    public partial class RegisterForm : Form
    {
        // Cập nhật chuỗi kết nối này để khớp với phiên bản SQL Server của bạn
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void RegisterButton_Click(object sender, EventArgs e)
        {
            // 1. Lấy giá trị
            string username = usernametb.Text.Trim();
            string password = passtb.Text;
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

            // 4. Gọi stored procedure
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    using SqlCommand cmd = new SqlCommand("sp_Register", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = dbRoleName;

                    using SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string status = reader["Status"].ToString()!;
                        string message = reader["Message"].ToString()!;

                        if (status == "Thành công")
                        {
                            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            OnRegistrationSuccess(username);
                        }
                        else
                        {
                            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // SP đưa ra lỗi cho tên đăng nhập trùng lặp, v.v.
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
