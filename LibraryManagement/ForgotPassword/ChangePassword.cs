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
    public partial class ChangePassword : Form
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _username;

        /// <summary>
        /// Creates the ChangePassword form for a specific user account.
        /// </summary>
        /// <param name="username">The username whose password will be changed.</param>
        public ChangePassword(string username)
        {
            InitializeComponent();
            _username = username;

            // Wire up events
            Verifybtn.Click += Verifybtn_Click;

            // Mask password inputs
            newpasstb.UseSystemPasswordChar = true;
            newpassconfirmtb.UseSystemPasswordChar = true;
        }

        private void Verifybtn_Click(object? sender, EventArgs e)
        {
            string newPassword = newpasstb.Text;
            string confirmPassword = newpassconfirmtb.Text;

            // ── Validation ──────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                newpasstb.Focus();
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                newpasstb.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                newpassconfirmtb.Focus();
                return;
            }

            // ── Update password in database ─────────────────────────
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ChangePassword", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = _username;
                cmd.Parameters.Add("@NewPassword", SqlDbType.NVarChar, 255).Value = newPassword;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int rowsAffected = reader.GetInt32(reader.GetOrdinal("RowsAffected"));
                    if (rowsAffected > 0)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tài khoản. Vui lòng thử lại.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cập nhật mật khẩu:\n{ex.Message}",
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Revealbtn1_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            newpasstb.UseSystemPasswordChar = !newpasstb.UseSystemPasswordChar;

            // Toggle between eye and eye_off images
            Revealbtn1.BackgroundImage = newpasstb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // password hidden - show eye
                : Properties.Resources.Eye_off;  // password visible - show eye_off
        }

        private void Revealbtn2_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            newpassconfirmtb.UseSystemPasswordChar = !newpassconfirmtb.UseSystemPasswordChar;

            // Toggle between eye and eye_off images
            Revealbtn2.BackgroundImage = newpassconfirmtb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // password hidden - show eye
                : Properties.Resources.Eye_off;  // password visible - show eye_off
        }
    }
}
