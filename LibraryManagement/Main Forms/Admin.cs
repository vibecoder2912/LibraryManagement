using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.Main_Forms
{
    public partial class Admin : Form
    {
        private readonly string _username;

        // Dashboard labels
        private Label lblTotalBooks = null!;
        private Label lblTotalUsers = null!;
        private Label lblBorrowedBooks = null!;
        private Label lblPendingRequests = null!;

        // User management
        private DataGridView dgvUsers = null!;
        private TabControl tabControl = null!;

        public Admin(string username)
        {
            InitializeComponent();
            _username = username;
            BuildUI();
            this.Load += Admin_Load;
        }

        // Keep default constructor for Designer
        public Admin() : this("admin") { }

        private void BuildUI()
        {
            this.Text = $"Quản trị viên - {_username}";
            this.ClientSize = new Size(900, 600);

            var menuStrip = new MenuStrip();
            var tsmiLogout = new ToolStripMenuItem("Đăng xuất");
            tsmiLogout.Click += (s, e) => RoleFormHelper.Logout(this);
            menuStrip.Items.Add(tsmiLogout);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // Tab 1: Dashboard
            var tabDashboard = new TabPage("Tổng quan");
            var dashPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 120,
                ColumnCount = 4,
                RowCount = 2
            };
            dashPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            dashPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            dashPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            dashPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            dashPanel.Controls.Add(MakeHeaderLabel("Tổng số sách"), 0, 0);
            dashPanel.Controls.Add(MakeHeaderLabel("Tổng người dùng"), 1, 0);
            dashPanel.Controls.Add(MakeHeaderLabel("Sách đang mượn"), 2, 0);
            dashPanel.Controls.Add(MakeHeaderLabel("Yêu cầu chờ"), 3, 0);

            lblTotalBooks = MakeValueLabel();
            lblTotalUsers = MakeValueLabel();
            lblBorrowedBooks = MakeValueLabel();
            lblPendingRequests = MakeValueLabel();

            dashPanel.Controls.Add(lblTotalBooks, 0, 1);
            dashPanel.Controls.Add(lblTotalUsers, 1, 1);
            dashPanel.Controls.Add(lblBorrowedBooks, 2, 1);
            dashPanel.Controls.Add(lblPendingRequests, 3, 1);

            var btnRefreshDash = new Button { Text = "Làm mới", Dock = DockStyle.Bottom, Height = 30 };
            btnRefreshDash.Click += (s, e) => LoadDashboard();

            tabDashboard.Controls.Add(dashPanel);
            tabDashboard.Controls.Add(btnRefreshDash);

            // Tab 2: User Management
            var tabUsers = new TabPage("Quản lý người dùng");
            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            var userBtnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            var btnAddUser = new Button { Text = "Thêm người dùng", Width = 130 };
            var btnEditUser = new Button { Text = "Sửa người dùng", Width = 130 };
            var btnDeleteUser = new Button { Text = "Xóa người dùng", Width = 130 };
            var btnResetPw = new Button { Text = "Đặt lại mật khẩu", Width = 130 };
            var btnRefreshUsers = new Button { Text = "Làm mới", Width = 80 };

            btnAddUser.Click += BtnAddUser_Click;
            btnEditUser.Click += BtnEditUser_Click;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            btnResetPw.Click += BtnResetPassword_Click;
            btnRefreshUsers.Click += (s, e) => LoadUsers();

            userBtnPanel.Controls.AddRange(new Control[] { btnAddUser, btnEditUser, btnDeleteUser, btnResetPw, btnRefreshUsers });

            tabUsers.Controls.Add(dgvUsers);
            tabUsers.Controls.Add(userBtnPanel);
            RoleFormHelper.AddSearchBar(tabUsers, dgvUsers);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabUsers);

            this.Controls.Add(tabControl);
        }

        private static Label MakeHeaderLabel(string text) => new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomCenter,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        private static Label MakeValueLabel() => new Label
        {
            Text = "—",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };

        private void Admin_Load(object? sender, EventArgs e)
        {
            LoadDashboard();
            LoadUsers();
        }

        private void LoadDashboard()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                lblTotalBooks.Text = ExecuteScalarStr(conn,
                    "SELECT ISNULL(SUM(TotalQuantity), 0) FROM Books");
                lblTotalUsers.Text = ExecuteScalarStr(conn,
                    "SELECT COUNT(*) FROM Users");
                lblBorrowedBooks.Text = ExecuteScalarStr(conn,
                    "SELECT COUNT(*) FROM Requests WHERE RequestType = 'Muon' AND Status = 1");
                lblPendingRequests.Text = ExecuteScalarStr(conn,
                    "SELECT COUNT(*) FROM Requests WHERE Status = 0");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải tổng quan:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ExecuteScalarStr(SqlConnection conn, string sql)
        {
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "0";
        }

        private void LoadUsers()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "SELECT u.UserID, a.Username, u.FullName, u.UserType, u.Email " +
                    "FROM Users u JOIN Accounts a ON u.Username = a.Username " +
                    "ORDER BY u.UserType, u.FullName", conn);

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvUsers.DataSource = dt;

                if (dgvUsers.Columns.Contains("UserID"))
                    dgvUsers.Columns["UserID"]!.HeaderText = "Mã";
                if (dgvUsers.Columns.Contains("Username"))
                    dgvUsers.Columns["Username"]!.HeaderText = "Tên đăng nhập";
                if (dgvUsers.Columns.Contains("FullName"))
                    dgvUsers.Columns["FullName"]!.HeaderText = "Họ và tên";
                if (dgvUsers.Columns.Contains("UserType"))
                    dgvUsers.Columns["UserType"]!.HeaderText = "Vai trò";
                if (dgvUsers.Columns.Contains("Email"))
                    dgvUsers.Columns["Email"]!.HeaderText = "Email";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải danh sách người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            var row = dgvUsers.SelectedRows[0];
            string username = row.Cells["Username"].Value?.ToString() ?? "";

            if (username.Equals(_username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa tài khoản của chính mình.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Xóa người dùng '{username}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "DELETE FROM Users WHERE Username = @Username; " +
                    "DELETE FROM Accounts WHERE Username = @Username", conn);
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.ExecuteNonQuery();

                MessageBox.Show("Đã xóa người dùng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                LoadDashboard();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi xóa người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            var row = dgvUsers.SelectedRows[0];
            string username = row.Cells["Username"].Value?.ToString() ?? "";

            var confirm = MessageBox.Show($"Đặt lại mật khẩu cho '{username}' thành 'REMOVED'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                string hashed = BCrypt.Net.BCrypt.HashPassword("REMOVED");

                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE Accounts SET Password = @Password WHERE Username = @Username", conn);
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = hashed;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Đã đặt lại mật khẩu cho '{username}' thành 'REMOVED'.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi đặt lại mật khẩu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  CREATE USER
        // ════════════════════════════════════════════════════════════
        private void BtnAddUser_Click(object? sender, EventArgs e)
        {
            using var dlg = BuildUserDialog("Thêm người dùng mới", null, null, null, null, showPassword: true);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var (username, fullName, email, role, password) = ExtractUserDialogValues(dlg);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được để trống.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string hashed = BCrypt.Net.BCrypt.HashPassword(password);

                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_Register", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = hashed;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;
                cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = role;
                cmd.ExecuteNonQuery();

                // Update FullName if provided (sp_Register sets FullName = Username by default)
                if (!string.IsNullOrWhiteSpace(fullName) && fullName != username)
                {
                    using var cmdUpdate = new SqlCommand(
                        "UPDATE Users SET FullName = @FullName WHERE Username = @Username", conn);
                    cmdUpdate.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    cmdUpdate.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                    cmdUpdate.ExecuteNonQuery();
                }

                MessageBox.Show("Đã thêm người dùng thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                LoadDashboard();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi thêm người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  UPDATE USER
        // ════════════════════════════════════════════════════════════
        private void BtnEditUser_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn người dùng cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvUsers.SelectedRows[0];
            string currentUsername = row.Cells["Username"].Value?.ToString() ?? "";
            string currentFullName = row.Cells["FullName"].Value?.ToString() ?? "";
            string currentEmail = row.Cells["Email"].Value?.ToString() ?? "";
            string currentRole = row.Cells["UserType"].Value?.ToString() ?? "";

            using var dlg = BuildUserDialog("Sửa người dùng", currentUsername, currentFullName,
                currentEmail, currentRole, showPassword: false);

            // Disable username editing for existing users
            if (dlg.Controls.Find("txtUsername", true).FirstOrDefault() is TextBox txtUser)
                txtUser.ReadOnly = true;

            if (dlg.ShowDialog() != DialogResult.OK) return;

            var (_, fullName, email, role, _) = ExtractUserDialogValues(dlg);

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                // Update Users table
                using var cmdUser = new SqlCommand(
                    "UPDATE Users SET FullName = @FullName, Email = @Email, UserType = @UserType " +
                    "WHERE Username = @Username", conn);
                cmdUser.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(fullName) ? currentUsername : fullName;
                cmdUser.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email;
                cmdUser.Parameters.Add("@UserType", SqlDbType.NVarChar, 20).Value = role;
                cmdUser.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = currentUsername;
                cmdUser.ExecuteNonQuery();

                // Update Accounts.RoleID to match the new role
                using var cmdRole = new SqlCommand(
                    "UPDATE Accounts SET RoleID = (SELECT RoleID FROM Roles WHERE RoleName = @RoleName) " +
                    "WHERE Username = @Username", conn);
                cmdRole.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = role;
                cmdRole.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = currentUsername;
                cmdRole.ExecuteNonQuery();

                MessageBox.Show("Đã cập nhật thông tin người dùng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cập nhật người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  SHARED USER DIALOG BUILDER
        // ════════════════════════════════════════════════════════════
        private static Form BuildUserDialog(string title,
            string? username, string? fullName, string? email, string? role,
            bool showPassword)
        {
            var form = new Form
            {
                Text = title,
                Size = new Size(420, showPassword ? 320 : 280),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            int y = 15;
            const int lblX = 15, txtX = 140, w = 240, h = 27, gap = 35;

            form.Controls.Add(new Label { Text = "Tên đăng nhập:", Location = new Point(lblX, y + 3), AutoSize = true });
            form.Controls.Add(new TextBox { Name = "txtUsername", Location = new Point(txtX, y), Size = new Size(w, h), Text = username ?? "" });
            y += gap;

            form.Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(lblX, y + 3), AutoSize = true });
            form.Controls.Add(new TextBox { Name = "txtFullName", Location = new Point(txtX, y), Size = new Size(w, h), Text = fullName ?? "" });
            y += gap;

            form.Controls.Add(new Label { Text = "Email:", Location = new Point(lblX, y + 3), AutoSize = true });
            form.Controls.Add(new TextBox { Name = "txtEmail", Location = new Point(txtX, y), Size = new Size(w, h), Text = email ?? "" });
            y += gap;

            form.Controls.Add(new Label { Text = "Vai trò:", Location = new Point(lblX, y + 3), AutoSize = true });
            var cboRole = new ComboBox
            {
                Name = "cboRole",
                Location = new Point(txtX, y),
                Size = new Size(w, h),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboRole.Items.AddRange(new object[] { "Student", "Lecturer", "Librarian", "Admin" });
            cboRole.SelectedItem = role ?? "Student";
            form.Controls.Add(cboRole);
            y += gap;

            if (showPassword)
            {
                form.Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(lblX, y + 3), AutoSize = true });
                form.Controls.Add(new TextBox
                {
                    Name = "txtPassword",
                    Location = new Point(txtX, y),
                    Size = new Size(w, h),
                    UseSystemPasswordChar = true
                });
                y += gap;
            }

            var btnOk = new Button { Text = "Lưu", Location = new Point(txtX, y), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Hủy", Location = new Point(txtX + 90, y), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            form.Controls.Add(btnOk);
            form.Controls.Add(btnCancel);
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form;
        }

        private static (string username, string fullName, string email, string role, string password) ExtractUserDialogValues(Form dlg)
        {
            string username = (dlg.Controls.Find("txtUsername", true).FirstOrDefault() as TextBox)?.Text.Trim() ?? "";
            string fullName = (dlg.Controls.Find("txtFullName", true).FirstOrDefault() as TextBox)?.Text.Trim() ?? "";
            string email = (dlg.Controls.Find("txtEmail", true).FirstOrDefault() as TextBox)?.Text.Trim() ?? "";
            string role = (dlg.Controls.Find("cboRole", true).FirstOrDefault() as ComboBox)?.SelectedItem?.ToString() ?? "Student";
            string password = (dlg.Controls.Find("txtPassword", true).FirstOrDefault() as TextBox)?.Text ?? "";
            return (username, fullName, email, role, password);
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer2_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}
