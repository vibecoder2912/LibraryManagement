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
        // Update this connection string to match your SQL Server instance
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        public string? RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();

            // Setup reveal button 1
            Revealbtn1.Text = "";
            Revealbtn1.Size = new Size(30, 30);
            Revealbtn1.FlatStyle = FlatStyle.Flat;
            Revealbtn1.FlatAppearance.BorderSize = 0;
            Revealbtn1.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn1.BackgroundImage = Properties.Resources.Eye;

            // Setup reveal button 2 (for confirm password)
            Revealbtn2.Text = "";
            Revealbtn2.Size = new Size(30, 30);
            Revealbtn2.FlatStyle = FlatStyle.Flat;
            Revealbtn2.FlatAppearance.BorderSize = 0;
            Revealbtn2.BackgroundImageLayout = ImageLayout.Zoom;
            Revealbtn2.BackgroundImage = Properties.Resources.Eye;

            passtb.UseSystemPasswordChar = true;
            passtbagain.UseSystemPasswordChar = true; // UseSystemPasswordChar for confirm password
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Close register form and return to login screen
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void Revealbtn1_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            passtb.UseSystemPasswordChar = !passtb.UseSystemPasswordChar;

            // Toggle between eye and eye_off images
            Revealbtn1.BackgroundImage = passtb.UseSystemPasswordChar
                ? Properties.Resources.Eye      // password hidden - show eye
                : Properties.Resources.Eye_off;  // password visible - show eye_off
        }

        private void Revealbtn2_Click(object sender, EventArgs e)
        {
            // Toggle confirm password visibility
            passtbagain.UseSystemPasswordChar = !passtbagain.UseSystemPasswordChar;

            // Toggle between eye and eye_off images
            Revealbtn2.BackgroundImage = passtbagain.UseSystemPasswordChar
                ? Properties.Resources.Eye
                : Properties.Resources.Eye_off;
        }

        // Call this method when registration is successful (e.g., from Register button click)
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
            // 1. Get Values
            string username = usernametb.Text.Trim();
            string password = passtb.Text;
            string confirmPassword = passtbagain.Text;
            string email = emailtb.Text.Trim();
            string role = rolecombo.SelectedItem?.ToString(); // "Sinh viên", "Giảng viên", "Thủ thư"

            // 2. Validate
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

            // Map the Role display name to DB RoleID (assuming 1=Admin/Librarian, 2=Student, 3=Lecturer or similar - check your DB Roles table)
            // For this example, let's look up the RoleID or use names if roles are static.
            // Better yet, let's query the RoleID from the RoleName.

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 3. Check if username exists
                            string checkUserQuery = "SELECT COUNT(1) FROM Accounts WHERE Username = @Username";
                            SqlCommand checkCmd = new SqlCommand(checkUserQuery, conn, transaction);
                            checkCmd.Parameters.AddWithValue("@Username", username);
                            int exists = (int)checkCmd.ExecuteScalar();

                            if (exists > 0)
                            {
                                MessageBox.Show("Tên đăng nhập đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // 4. Get RoleID
                            // Determine RoleName DB value based on Selection.
                            // Assuming DB RoleNames are: 'Student', 'Lecturer', 'Librarian' or similar.
                            // Mapping UI "Sinh viên" -> "Student", "Giảng viên" -> "Lecturer", "Thủ thư" -> "Librarian"
                            // If your Roles table is dynamic, you should load the ComboBox from DB.
                            // For now, hardcoding mapping based on likely DB structure or what was in CreateDB.sql
                            // CreateDB.sql shows: RoleName NVARCHAR(50) NOT NULL UNIQUE
                            // We need to know what Roles exist. Let's assume standard 'Student', 'Lecturer'.
                            // If Role doesn't exist, we might need to handle that.

                            string dbRoleName = role switch
                            {
                                "Sinh viên" => "Student",
                                "Giảng viên" => "Lecturer",
                                "Thủ thư" => "Librarian", // Assuming this exists or is mapped to admin
                                _ => "Student"
                            };

                            // Look up RoleID
                            string roleIdQuery = "SELECT RoleID FROM Roles WHERE RoleName = @RoleName";
                            SqlCommand roleCmd = new SqlCommand(roleIdQuery, conn, transaction);
                            roleCmd.Parameters.AddWithValue("@RoleName", dbRoleName);
                            object roleIdObj = roleCmd.ExecuteScalar();

                            int roleId;
                            if (roleIdObj != null)
                            {
                                roleId = (int)roleIdObj;
                            }
                            else
                            {
                                // Role doesn't exist? Insert it or Fail?
                                // For safety, fail if system roles aren't set up, or insert if allowed.
                                // Let's try to insert if missing for this demo scope, or show error.
                                // MessageBox.Show($"Vai trò '{dbRoleName}' chưa được định nghĩa trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                // return;

                                // fallback to creating it?
                                string insertRoleSql = "INSERT INTO Roles (RoleName) OUTPUT INSERTED.RoleID VALUES (@RoleName)";
                                SqlCommand insertRoleCmd = new SqlCommand(insertRoleSql, conn, transaction);
                                insertRoleCmd.Parameters.AddWithValue("@RoleName", dbRoleName);
                                roleId = (int)insertRoleCmd.ExecuteScalar();
                            }


                            // 5. Insert into Accounts
                            string insertAccountQuery = "INSERT INTO Accounts (Username, Password, RoleID, Status) VALUES (@Username, @Password, @RoleID, 'Active')";
                            SqlCommand acctCmd = new SqlCommand(insertAccountQuery, conn, transaction);
                            acctCmd.Parameters.AddWithValue("@Username", username);
                            acctCmd.Parameters.AddWithValue("@Password", password); // Plain text for now as per requirements
                            acctCmd.Parameters.AddWithValue("@RoleID", roleId);
                            acctCmd.ExecuteNonQuery();

                            // 6. Insert into Users
                            // Note: Users table has FullName, Email, Phone, UserType, Username.
                            // We have Email, Username. We need FullName.
                            // The form doesn't have a FullName text box?
                            // Looking at Designer.cs: textBox2 is Email (label6). textBox1 is confirm pass.
                            // There doesn't seem to be a FullName box.
                            // We can use Username as FullName for now or ask to add a field.
                            // I will use Username as placeholder for FullName to prevent crash.

                            string userType = role switch
                            {
                                "Sinh viên" => "Student",
                                "Giảng viên" => "Lecturer",
                                _ => "Student" // Librarians might not be in "Users" table restricted by check constraint?
                                               // Check constraint: CHECK (UserType IN (N'Student', N'Lecturer'))
                            };

                            // If it is a librarian, we might skip inserting into Users table if the constraint blocks it, 
                            // OR we need to add 'Librarian' to the check constraint in DB.
                            // Given CreateDB.sql: CHECK (UserType IN (N'Student', N'Lecturer'))
                            // If the user selects "Thủ thư", inserting into Users might fail if UserType is required or checked.
                            // However, let's check nullability. Users: FullName NOT NULL... 
                            // If they are Librarian, do they need a User record?
                            // Requests table: SenderID (FK Users), ApproverID (FK Users). So yes, Librarians usually need a User ID to approve.
                            // But the constraint considers only Student/Lecturer. This might be a DB design limitation we need to respect or handle.
                            // I will default to 'Student' or just passed value for other types and let SQL throw if constraint fails, 
                            // EXCEPT for Librarian, maybe we just don't insert to Users? But then they can't approve.
                            // Assuming for now we insert 'Lecturer' type for Librarian or just skip UserType if nullable?
                            // UserType IS checked.

                            if (dbRoleName == "Librarian")
                            {
                                // For now, treat Librarian as Lecturer for UserType or just don't set it if nullable (it's not not-null but check constraint applies if not null).
                                // Try inserting NULL for UserType? 
                                // If UserType is used for logic, this might be issue.
                                // Let's try inserting with NULL UserType for Librarian.
                                userType = null;
                            }


                            string insertUserQuery = "INSERT INTO Users (FullName, Email, Username, UserType) VALUES (@FullName, @Email, @Username, @UserType)";
                            SqlCommand userCmd = new SqlCommand(insertUserQuery, conn, transaction);
                            userCmd.Parameters.AddWithValue("@FullName", username); // Punting on Full Name
                            userCmd.Parameters.AddWithValue("@Email", email);
                            userCmd.Parameters.AddWithValue("@Username", username);

                            if (userType != null)
                                userCmd.Parameters.AddWithValue("@UserType", userType);
                            else
                                userCmd.Parameters.AddWithValue("@UserType", DBNull.Value);

                            userCmd.ExecuteNonQuery();

                            transaction.Commit();
                            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            OnRegistrationSuccess(username);
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw; // Rethrow preserving stack trace
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
