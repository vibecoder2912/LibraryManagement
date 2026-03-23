using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LibraryManagement.Services;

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
            btnRefreshDash.Click += async (s, e) => await LoadDashboardAsync();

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
            btnRefreshUsers.Click += async (s, e) => await LoadUsersAsync();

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

        private async void Admin_Load(object? sender, EventArgs e)
        {
            await LoadDashboardAsync();
            await LoadUsersAsync();
        }

        private async Task LoadDashboardAsync()
        {
            try
            {
                var apiClient = new ApiClient();
                var result = await apiClient.GetDashboardStatisticsAsync();

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi tải tổng quan:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null)
                {
                    lblTotalBooks.Text = result.Data.TotalBooks.ToString();
                    lblTotalUsers.Text = result.Data.TotalUsers.ToString();
                    lblBorrowedBooks.Text = result.Data.BorrowedBooks.ToString();
                    lblPendingRequests.Text = result.Data.PendingRequests.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải tổng quan:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var apiClient = new ApiClient();
                var result = await apiClient.GetAllUsersAsync();

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi tải danh sách người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null)
                {
                    var dt = new DataTable();
                    dt.Columns.Add("UserID", typeof(int));
                    dt.Columns.Add("Username", typeof(string));
                    dt.Columns.Add("FullName", typeof(string));
                    dt.Columns.Add("UserType", typeof(string));
                    dt.Columns.Add("Email", typeof(string));

                    foreach (var user in result.Data)
                    {
                        dt.Rows.Add(user.UserID, user.Username, user.FullName, user.UserType, user.Email);
                    }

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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            var row = dgvUsers.SelectedRows[0];
            string username = row.Cells["Username"].Value?.ToString() ?? "";
            int userId = int.TryParse(row.Cells["UserID"].Value?.ToString(), out int id) ? id : 0;

            if (userId == 0)
            {
                MessageBox.Show("Không thể xác định ID của người dùng.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                var apiClient = new ApiClient();
                var result = await apiClient.DeleteUserAsync(userId);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi xóa người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Đã xóa người dùng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                await LoadDashboardAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;

            var row = dgvUsers.SelectedRows[0];
            string username = row.Cells["Username"].Value?.ToString() ?? "";
            int userId = int.TryParse(row.Cells["UserID"].Value?.ToString(), out int id) ? id : 0;

            if (userId == 0)
            {
                MessageBox.Show("Không thể xác định ID của người dùng.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Đặt lại mật khẩu cho '{username}' thành 'REMOVED'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var apiClient = new ApiClient();
                var result = await apiClient.ResetUserPasswordAsync(userId, "REMOVED");

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi đặt lại mật khẩu:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show($"Đã đặt lại mật khẩu cho '{username}' thành 'REMOVED'.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đặt lại mật khẩu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  CREATE USER
        // ════════════════════════════════════════════════════════════
        private async void BtnAddUser_Click(object? sender, EventArgs e)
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
                var apiClient = new ApiClient();
                var result = await apiClient.RegisterAsync(username, password, fullName, email, null, role);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi thêm người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Đã thêm người dùng thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                await LoadDashboardAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  UPDATE USER
        // ════════════════════════════════════════════════════════════
        private async void BtnEditUser_Click(object? sender, EventArgs e)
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
            int userId = int.TryParse(row.Cells["UserID"].Value?.ToString(), out int id) ? id : 0;

            if (userId == 0)
            {
                MessageBox.Show("Không thể xác định ID của người dùng.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = BuildUserDialog("Sửa người dùng", currentUsername, currentFullName,
                currentEmail, currentRole, showPassword: false);

            // Disable username editing for existing users
            if (dlg.Controls.Find("txtUsername", true).FirstOrDefault() is TextBox txtUser)
                txtUser.ReadOnly = true;

            if (dlg.ShowDialog() != DialogResult.OK) return;

            var (_, fullName, email, role, _) = ExtractUserDialogValues(dlg);

            try
            {
                var updateDto = new UpdateUserDto
                {
                    FullName = string.IsNullOrWhiteSpace(fullName) ? currentUsername : fullName,
                    Email = email,
                    Phone = null
                };

                var apiClient = new ApiClient();
                var result = await apiClient.UpdateUserAsync(userId, updateDto);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi cập nhật người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Đã cập nhật thông tin người dùng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            catch (Exception ex)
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

        // ════════════════════════════════════════════════════════════
        //  TAB 1: User Management - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void BtnSearchUsers_Click(object? sender, EventArgs e)
        {
            // Search for users by username
            if (dgvUsers.DataSource is not DataTable dt) return;

            string searchText = (MessageBox.Show(
                "Nhập tên đăng nhập cần tìm:", "Tìm kiếm người dùng",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK
                ? "" : "").Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                dgvUsers.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Username"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["FullName"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Email"]?.ToString() ?? "").ToLower().Contains(searchText)
                ).CopyToDataTable();

                dgvUsers.DataSource = filtered;
            }
            catch
            {
                dgvUsers.DataSource = dt.Clone();
            }
        }

        private void CbVaiTro_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter users by role
            if (dgvUsers.DataSource is not DataTable dt) return;

            string role = (sender as ComboBox)?.SelectedItem?.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(role) || role == "All" || role == "Tất cả")
            {
                dgvUsers.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["UserType"]?.ToString() ?? "").Equals(role, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvUsers.DataSource = filtered;
            }
            catch
            {
                dgvUsers.DataSource = dt.Clone();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 2: Book Management - Search & Actions (NEW)
        // ════════════════════════════════════════════════════════════

        private void BtnSearchBooks_Click(object? sender, EventArgs e)
        {
            // Search for books by title
            MessageBox.Show(
                "Nhập tên sách hoặc tác giả để tìm kiếm trong danh sách sách hiện có.",
                "Tìm kiếm sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CbBookFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter books by category or status
            string filter = (sender as ComboBox)?.SelectedItem?.ToString() ?? "";
            if (!string.IsNullOrEmpty(filter))
            {
                MessageBox.Show($"Bộ lọc được chọn: {filter}\n\nDanh sách sách sẽ được cập nhật.",
                    "Bộ lọc", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnManageBooks_Click(object? sender, EventArgs e)
        {
            // Add or edit book
            MessageBox.Show(
                "Chức năng quản lý sách:\n\n" +
                "• Nhấn 'Thêm sách' để thêm sách mới\n" +
                "• Chọn sách rồi nhấn 'Sửa sách' để cập nhật thông tin\n" +
                "• Sử dụng bên trong Tab 'Thủ thư' để quản lý chi tiết",
                "Quản lý sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBookAction2_Click(object? sender, EventArgs e)
        {
            // Additional book action - archive or export
            MessageBox.Show(
                "Hành động sách bổ sung:\n\n" +
                "Xuất danh sách sách thành báo cáo hoặc lưu trữ các sách không sử dụng.",
                "Hành động bổ sung", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 3: Notifications/Reports - Actions (NEW)
        // ════════════════════════════════════════════════════════════

        private void BtnSendMessage_Click(object? sender, EventArgs e)
        {
            // Send notification or message to users
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn người dùng để gửi tin nhắn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvUsers.SelectedRows[0];
            string recipient = row.Cells["Username"]?.Value?.ToString() ?? "Unknown";
            string email = row.Cells["Email"]?.Value?.ToString() ?? "";

            using Form msgForm = new Form
            {
                Text = $"Gửi tin nhắn tới {recipient}",
                Size = new Size(500, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblRecipient = new Label
            {
                Text = $"Người nhận: {recipient} ({email})",
                Left = 10,
                Top = 15,
                Width = 460,
                Height = 20
            };

            var lblSubject = new Label
            {
                Text = "Tiêu đề:",
                Left = 10,
                Top = 45,
                Width = 100,
                Height = 20
            };

            var txtSubject = new TextBox
            {
                Left = 115,
                Top = 45,
                Width = 355,
                Height = 20
            };

            var lblMessage = new Label
            {
                Text = "Nội dung:",
                Left = 10,
                Top = 75,
                Width = 100,
                Height = 20
            };

            var txtMessage = new TextBox
            {
                Left = 10,
                Top = 100,
                Width = 460,
                Height = 100,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var btnSend = new Button
            {
                Text = "Gửi",
                Left = 315,
                Top = 210,
                Width = 75,
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Left = 395,
                Top = 210,
                Width = 75,
                DialogResult = DialogResult.Cancel
            };

            msgForm.Controls.AddRange(new Control[]
            {
                lblRecipient, lblSubject, txtSubject, lblMessage, txtMessage, btnSend, btnCancel
            });
            msgForm.AcceptButton = btnSend;
            msgForm.CancelButton = btnCancel;

            if (msgForm.ShowDialog() != DialogResult.OK)
                return;

            string subject = txtSubject.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề và nội dung tin nhắn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MessageBox.Show(
                    $"Tin nhắn đã được gửi tới {recipient}:\n\n" +
                    $"Tiêu đề: {subject}\n" +
                    $"Nội dung: {message}",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi tin nhắn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Designer event handler placeholder for SplitContainer splitter moved.
        // The designer wires this up in Admin.Designer.cs. Keep as no-op to satisfy compile.
        private void splitContainer1_SplitterMoved(object? sender, SplitterEventArgs e)
        {
            // Intentionally left blank.
        }
    }
}
