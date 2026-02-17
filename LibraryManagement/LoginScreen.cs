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
        // Update this connection string to match your SQL Server instance
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        public LoginScreen()
        {
            InitializeComponent();

            // Setup the reveal button with images
            Revealbtn.Text = "";
            Revealbtn.Size = new Size(30, 30);
            Revealbtn.FlatStyle = FlatStyle.Flat;
            Revealbtn.FlatAppearance.BorderSize = 0;
            Revealbtn.BackgroundImageLayout = ImageLayout.Zoom;

            // Start with password hidden, show eye icon
            Revealbtn.BackgroundImage = Properties.Resources.Eye;
            passtb.UseSystemPasswordChar = true;
        }

        private void Revealbtn_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            passtb.UseSystemPasswordChar = !passtb.UseSystemPasswordChar;

            // Toggle between eye and eye_off images
            Revealbtn.BackgroundImage = passtb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // password hidden - show eye
                : Properties.Resources.Eye_off;  // password visible - show eye_off
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = usernametb.Text.Trim();
            string password = passtb.Text;

            // --- Input validation ---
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

            // --- Database authentication ---
            try
            {
                using SqlConnection conn = new SqlConnection(ConnectionString);
                conn.Open();

                // Parameterized query to prevent SQL injection and get role information
                const string query =
                    "SELECT a.Password, a.Status, r.RoleName " +
                    "FROM Accounts a " +
                    "INNER JOIN Roles r ON a.RoleID = r.RoleID " +
                    "WHERE a.Username = @Username";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    // Username not found – use a generic message to avoid username enumeration
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string storedPassword = reader.GetString(reader.GetOrdinal("Password"));
                string status = reader.GetString(reader.GetOrdinal("Status"));
                string roleName = reader.GetString(reader.GetOrdinal("RoleName"));

                // Check if the account is locked
                if (status == "Locked")
                {
                    MessageBox.Show("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.",
                        "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verify password (plain-text comparison for now; replace with hash check later)
                if (storedPassword != password)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --- Login successful ---
                MessageBox.Show("Đăng nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Hide login form and show appropriate form based on role
                this.Hide();
                Form mainForm = roleName switch
                {
                    "Student" => new Student(username),
                    "Lecturer" => new Lecturer(username),
                    "Librarian" => new Librarian(username),
                    _ => throw new InvalidOperationException($"Unknown role: {roleName}")
                };
                mainForm.FormClosed += (s, args) => this.Close(); // Close login form when main form closes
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
            // Show register form as modal dialog
            using (var registerForm = new RegisterForm())
            {
                DialogResult result = registerForm.ShowDialog(this);

                // Clear password field for security
                passtb.Clear();

                // If user successfully registered, optionally pre-fill username
                if (result == DialogResult.OK)
                {
                    // Optionally: usernametb.Text = registerForm.RegisteredUsername;
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Return focus to username field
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
