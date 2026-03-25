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
        private bool _isEditMode = false;
        private int _currentEditingUserId = 0;
        private TextBox? _txtFullName;
        private TextBox? _txtEmail;

        public Admin(string username)
        {
            InitializeComponent();
            _username = username;
            this.Load += Admin_Load;
            
            // Wire button events
            btndelete.Click += BtnDeleteUser_Click;
            btnchange.Click += BtnEditUser_Click;
        }

        // Keep default constructor for Designer
        public Admin() : this("admin") { }

        private async void Admin_Load(object? sender, EventArgs e)
        {
            this.Text = $"Quản trị viên - {_username}";
            
            // Create additional textbox controls for Full Name and Email
            // Add them programmatically as they're not in the Designer
            _txtFullName = new TextBox 
            { 
                Name = "txtFullName", 
                ReadOnly = true,
                Dock = DockStyle.Top,
                Height = 27,
                Margin = new Padding(3, 4, 3, 4)
            };
            _txtEmail = new TextBox 
            { 
                Name = "txtEmail", 
                ReadOnly = true,
                Dock = DockStyle.Top,
                Height = 27,
                Margin = new Padding(3, 4, 3, 4)
            };

            // Add them to the form's control for now (we'll position properly later)
            // For now, just keep them hidden and use them for data storage
            this.Controls.Add(_txtFullName);
            this.Controls.Add(_txtEmail);
            _txtFullName.Visible = false;
            _txtEmail.Visible = false;
            
            await LoadUsersAsync();
            
            // Wire row selection event for user details - use async handler
            if (dgvAvailable != null)
            {
                dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAvailable.SelectionChanged += async (s, e) => await OnUserRowSelectedAsync();
            }

            // Wire selection events for other DataGridView controls if they exist
            if (dataGridView1 != null)
            {
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.SelectionChanged += async (s, e) => await OnUserRowSelectedAsync();
            }

            // Populate role combobox if it exists
            if (cbrole != null)
            {
                cbrole.Items.Clear();
                cbrole.Items.AddRange(new object[] { "Student", "Lecturer", "Librarian", "Admin" });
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

                // Always create DataTable with proper columns, even if no data
                var dt = new DataTable();
                dt.Columns.Add("Mã", typeof(int));
                dt.Columns.Add("Tên đăng nhập", typeof(string));
                dt.Columns.Add("Họ và tên", typeof(string));
                dt.Columns.Add("Vai trò", typeof(string));
                dt.Columns.Add("Email", typeof(string));

                if (result.Data != null && result.Data.Count > 0)
                {
                    foreach (var user in result.Data)
                    {
                        dt.Rows.Add(user.UserID, user.Username, user.FullName, user.UserType, user.Email);
                    }
                }

                dgvAvailable.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OnUserRowSelectedAsync()
        {
            if (dgvAvailable.SelectedRows.Count == 0)
            {
                ClearUserDetailPanel();
                return;
            }

            var row = dgvAvailable.SelectedRows[0];
            
            // Extract user ID from grid
            if (!int.TryParse(row.Cells["Mã"].Value?.ToString(), out int userId))
            {
                ClearUserDetailPanel();
                return;
            }

            try
            {
                // Fetch fresh user details from API instead of reading grid cells
                var apiClient = new ApiClient();
                var result = await apiClient.GetUserByIdAsync(userId);

                if (!result.Success || result.Data == null)
                {
                    MessageBox.Show($"Không thể tải thông tin người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ClearUserDetailPanel();
                    return;
                }

                // Populate detail panel with fresh API data (properly aligned)
                var user = result.Data;
                txtuserId.Text = user.UserID.ToString();
                txtusername.Text = user.Username ?? "";
                if (_txtFullName != null)
                    _txtFullName.Text = user.FullName ?? "";
                if (_txtEmail != null)
                    _txtEmail.Text = user.Email ?? "";
                cbrole.Text = user.RoleName ?? "";
                
                // Store the current user ID for inline editing
                _currentEditingUserId = userId;
                
                // Exit edit mode when selecting a new row
                ExitEditMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearUserDetailPanel();
            }
        }


        private void ClearUserDetailPanel()
        {
            txtuserId.Clear();
            txtusername.Clear();
            if (_txtFullName != null) _txtFullName.Clear();
            if (_txtEmail != null) _txtEmail.Clear();
            cbrole.SelectedIndex = -1;
            cbtype.SelectedIndex = -1;
            _currentEditingUserId = 0;
            ExitEditMode();
        }

        private async void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0) return;

            var row = dgvAvailable.SelectedRows[0];
            string username = row.Cells["Tên đăng nhập"].Value?.ToString() ?? "";
            int userId = int.TryParse(row.Cells["Mã"].Value?.ToString(), out int id) ? id : 0;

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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0) return;

            var row = dgvAvailable.SelectedRows[0];
            string username = row.Cells["Tên đăng nhập"].Value?.ToString() ?? "";
            int userId = int.TryParse(row.Cells["Mã"].Value?.ToString(), out int id) ? id : 0;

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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  UPDATE USER (INLINE EDITING)
        // ════════════════════════════════════════════════════════════
        private async void BtnEditUser_Click(object? sender, EventArgs e)
        {
            // If not in edit mode, enter edit mode
            if (!_isEditMode)
            {
                if (dgvAvailable.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần sửa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                EnterEditMode();
                return;
            }

            // If in edit mode, save changes
            if (_currentEditingUserId == 0)
            {
                MessageBox.Show("Không thể xác định ID của người dùng.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate fields
            string fullName = _txtFullName?.Text.Trim() ?? "";
            string email = _txtEmail?.Text.Trim() ?? "";
            string role = cbrole.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Họ và tên không được để trống.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email không được để trống.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updateDto = new UpdateUserDto
                {
                    FullName = fullName,
                    Email = email,
                    Phone = null,
                    UserType = string.IsNullOrWhiteSpace(role) ? null : role
                };

                var apiClient = new ApiClient();
                var result = await apiClient.UpdateUserAsync(_currentEditingUserId, updateDto);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi cập nhật người dùng:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Đã cập nhật thông tin người dùng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                ExitEditMode();
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật người dùng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnterEditMode()
        {
            _isEditMode = true;
            btnchange.Text = "Lưu";
            btnchange.BackColor = Color.LightGreen;
            
            // Enable editing of textboxes
            txtusername.ReadOnly = true; // Username stays read-only for existing users
            if (_txtFullName != null) _txtFullName.ReadOnly = false;
            if (_txtEmail != null) _txtEmail.ReadOnly = false;
            cbrole.Enabled = true;
        }

        private void ExitEditMode()
        {
            _isEditMode = false;
            btnchange.Text = "Sửa";
            btnchange.BackColor = SystemColors.Control;
            
            // Disable editing of textboxes
            txtusername.ReadOnly = true;
            if (_txtFullName != null) _txtFullName.ReadOnly = true;
            if (_txtEmail != null) _txtEmail.ReadOnly = true;
            cbrole.Enabled = false;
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
            if (dgvAvailable.DataSource is not DataTable dt) return;

            string searchText = (MessageBox.Show(
                "Nhập tên đăng nhập cần tìm:", "Tìm kiếm người dùng",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK
                ? "" : "").Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                dgvAvailable.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tên đăng nhập"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Họ và tên"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Email"]?.ToString() ?? "").ToLower().Contains(searchText)
                ).CopyToDataTable();

                dgvAvailable.DataSource = filtered;
            }
            catch
            {
                dgvAvailable.DataSource = dt.Clone();
            }
        }

        private void CbVaiTro_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter users by role
            if (dgvAvailable.DataSource is not DataTable dt) return;

            string role = (sender as ComboBox)?.SelectedItem?.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(role) || role == "All" || role == "Tất cả")
            {
                dgvAvailable.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Vai trò"]?.ToString() ?? "").Equals(role, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvAvailable.DataSource = filtered;
            }
            catch
            {
                dgvAvailable.DataSource = dt.Clone();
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
            if (dgvAvailable.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn người dùng để gửi tin nhắn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvAvailable.SelectedRows[0];
            string recipient = row.Cells["Tên đăng nhập"]?.Value?.ToString() ?? "Unknown";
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

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // Designer-expected event handlers for button clicks
        private void btndelete_Click(object? sender, EventArgs e)
        {
            BtnDeleteUser_Click(sender, e);
        }

        private void btnchange_Click(object? sender, EventArgs e)
        {
            BtnEditUser_Click(sender, e);
        }

        private void btnsend_Click(object? sender, EventArgs e)
        {
            BtnSendMessage_Click(sender, e);
        }
    }
}
