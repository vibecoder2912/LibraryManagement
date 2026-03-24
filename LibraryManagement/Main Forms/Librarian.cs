using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using LibraryManagement.Services;

namespace LibraryManagement.Main_Forms
{
    public partial class Librarian : Form
    {
        private readonly string _username;
        private int _userId;

        // Control name mappings from Designer to code
        private DataGridView dgvyccd => dataGridView1;
        private DataGridView dgvBooks => dgvbook;
        private DataGridView dgvBorrowing => dataGridView2;
        private DataGridView dgvHistory => dgvhistory;

        public Librarian(string username)
        {
            InitializeComponent();
            _username = username;

            this.Load += Librarian_Load;
            btnApprove.Click += BtnDuyet_Click;
            btnReject.Click += BtnTuChoi_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvbook.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvhistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView1, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dgvbook.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvbook, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dataGridView2.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView2, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dgvhistory.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvhistory, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);

            RoleFormHelper.AddSearchBar(tabPage1, dataGridView1);
            RoleFormHelper.AddSearchBar(tabPage2, dgvbook);
            RoleFormHelper.AddSearchBar(tabPage3, dataGridView2);
            RoleFormHelper.AddSearchBar(tabPage4, dgvhistory);
        }

        private void Librarian_Load(object? sender, EventArgs e)
        {
            try
            {
                // Use CurrentUserId from AppConfig (set during login) instead of DatabaseHelper
                _userId = AppConfig.CurrentUserId;

                this.Text = $"Thủ thư - {_username}";

                LoadPendingRequests();
                LoadBooks();
                LoadBorrowingBooks();
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT DUYỆT (btnApprove)
        // ════════════════════════════════════════════════════════════
        private async void BtnDuyet_Click(object? sender, EventArgs e)
        {
            if (dgvyccd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần duyệt từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvyccd.SelectedRows[0];
            int requestId = 0;
            string requestType = "";

            if (dgvyccd.Columns.Contains("Mã yêu cầu"))
                requestId = Convert.ToInt32(row.Cells["Mã yêu cầu"].Value);
            if (dgvyccd.Columns.Contains("Loại yêu cầu"))
                requestType = row.Cells["Loại yêu cầu"].Value?.ToString() ?? "";
            else if (dgvyccd.Columns.Contains("RequestType"))
                requestType = row.Cells["RequestType"].Value?.ToString() ?? "";

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.ApproveRequestAsync(requestId);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi duyệt yêu cầu:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message ?? "Yêu cầu đã được duyệt thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadPendingRequests();
                await LoadBooks();
                await LoadBorrowingBooks();
                await LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi duyệt yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT TỪ CHỐI (btnReject)
        // ════════════════════════════════════════════════════════════
        private async void BtnTuChoi_Click(object? sender, EventArgs e)
        {
            if (dgvyccd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần từ chối từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvyccd.SelectedRows[0];
            int requestId = 0;

            if (dgvyccd.Columns.Contains("Mã yêu cầu"))
                requestId = Convert.ToInt32(row.Cells["Mã yêu cầu"].Value);

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string? reason = ShowInputDialog("Nhập lý do từ chối:", "Từ chối yêu cầu");
            if (reason == null) return; // cancelled

            try
            {
                var apiClient = new ApiClient();
                var result = await apiClient.RejectRequestAsync(requestId, reason);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi từ chối yêu cầu:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message ?? "Yêu cầu đã được từ chối.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadPendingRequests();
                await LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi từ chối yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT THÊM SÁCH (btnAddBook)
        // ════════════════════════════════════════════════════════════
        private async void BtnAddBook_Click(object? sender, EventArgs e)
        {
            using (var formBookInput = new FormBookInput())
            {
                if (formBookInput.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var apiClient = new ApiClient();
                        var result = await apiClient.AddBookAsync(
                            formBookInput.BookTitle,
                            formBookInput.Author,
                            formBookInput.Category,
                            formBookInput.TotalQuantity);

                        if (result.Success)
                        {
                            MessageBox.Show(
                                $"Thêm sách thành công!\n\nTiêu đề: {formBookInput.BookTitle}\nTác giả: {formBookInput.Author}",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Refresh the books grid
                            await LoadBooks();
                        }
                        else
                        {
                            MessageBox.Show(
                                $"Lỗi thêm sách:\n{result.Message}",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Lỗi thêm sách:\n{ex.Message}",
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT CẬP NHẬT SÁCH (btnUpdateBook)
        // ════════════════════════════════════════════════════════════
        private async void BtnUpdateBook_Click(object? sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn một sách để cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dgvBooks.SelectedRows[0];
                int bookId = Convert.ToInt32(selectedRow.Cells[0].Value);
                string title = selectedRow.Cells[1].Value?.ToString() ?? "";
                string author = selectedRow.Cells[2].Value?.ToString() ?? "";
                string category = selectedRow.Cells[3].Value?.ToString() ?? "";
                int totalQuantity = Convert.ToInt32(selectedRow.Cells[4].Value);

                using (var formBookInput = new FormBookInput(title, author, category, totalQuantity))
                {
                    if (formBookInput.ShowDialog() == DialogResult.OK)
                    {
                        var apiClient = new ApiClient();
                        var result = await apiClient.UpdateBookAsync(
                            bookId,
                            formBookInput.BookTitle,
                            formBookInput.Author,
                            formBookInput.Category,
                            formBookInput.TotalQuantity);

                        if (result.Success)
                        {
                            MessageBox.Show(
                                $"Cập nhật sách thành công!\n\nTiêu đề: {formBookInput.BookTitle}\nTác giả: {formBookInput.Author}",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Refresh the books grid
                            await LoadBooks();
                        }
                        else
                        {
                            MessageBox.Show(
                                $"Lỗi cập nhật sách:\n{result.Message}",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi cập nhật sách:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  DATA LOADING — populate the four DataGridViews
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Loads pending requests into dgvyccd (tab "Yêu cầu chờ duyệt").
        /// </summary>
        private async Task LoadPendingRequests()
        {
            try
            {
                await RoleFormHelper.LoadPendingRequests(dgvyccd);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải yêu cầu chờ duyệt:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads all books into dgvBooks (tab "Sách trong thư viện").
        /// </summary>
        private async Task LoadBooks()
        {
            try
            {
                await RoleFormHelper.LoadAllBooks(dgvBooks);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads currently borrowed books into dgvBorrowing (tab "Sách đang được mượn").
        /// </summary>
        private async Task LoadBorrowingBooks()
        {
            try
            {
                await RoleFormHelper.LoadAllBorrowingBooks(dgvBorrowing);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải sách đang được mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads transaction history into dgvHistory (tab "Lịch sử giao dịch").
        /// </summary>
        private async Task LoadHistory()
        {
            try
            {
                await RoleFormHelper.LoadRequestHistory(dgvHistory);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HÀM HỖ TRỢ
        // ════════════════════════════════════════════════════════════

        private static string? ShowInputDialog(string prompt, string title)
        {
            using Form inputForm = new Form();
            inputForm.Text = title;
            inputForm.Size = new Size(400, 180);
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;

            Label lblPrompt = new Label() { Text = prompt, Left = 10, Top = 15, Width = 360 };
            TextBox txtInput = new TextBox() { Left = 10, Top = 45, Width = 360 };
            Button btnOk = new Button() { Text = "OK", Left = 210, Top = 85, Width = 75, DialogResult = DialogResult.OK };
            Button btnCancel = new Button() { Text = "Hủy", Left = 295, Top = 85, Width = 75, DialogResult = DialogResult.Cancel };

            inputForm.Controls.AddRange(new Control[] { lblPrompt, txtInput, btnOk, btnCancel });
            inputForm.AcceptButton = btnOk;
            inputForm.CancelButton = btnCancel;

            return inputForm.ShowDialog() == DialogResult.OK ? txtInput.Text : null;
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvBooks_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void đôiMâtKhâuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePassword(_username))
            {
                changeForm.ShowDialog(this);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        // ════════════════════════════════════════════════════════════
        //  TAB 1: Pending Requests - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            // Filter dataGridView1 (pending requests) based on search text
            if (dgvyccd.DataSource is not DataTable dt) return;

            string searchText = (txtbookname?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvyccd.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Tên người gửi"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã yêu cầu"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvyccd.DataSource = filtered;
            }
            catch
            {
                // No matching rows
                dgvyccd.DataSource = dt.Clone();
            }
        }

        private void CbRequest_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter pending requests by request type
            if (dgvyccd.DataSource is not DataTable dt) return;

            string requestType = (cbrequest?.SelectedItem?.ToString()?.Trim() ?? "");
            if (string.IsNullOrEmpty(requestType) || requestType == "All")
            {
                dgvyccd.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Loại yêu cầu"]?.ToString() ?? "").Equals(requestType, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvyccd.DataSource = filtered;
            }
            catch
            {
                dgvyccd.DataSource = dt.Clone();
            }
        }

        private void CbRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter pending requests by user role
            if (dgvyccd.DataSource is not DataTable dt) return;

            string role = (cbrole?.SelectedItem?.ToString()?.Trim() ?? "");
            if (string.IsNullOrEmpty(role) || role == "All")
            {
                dgvyccd.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Loại yêu cầu"]?.ToString() ?? "").Equals(role, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvyccd.DataSource = filtered;
            }
            catch
            {
                dgvyccd.DataSource = dt.Clone();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 2: Books Management - Action Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button1_Click(object? sender, EventArgs e)
        {
            // Edit/Delete book action - delegates to BtnUpdateBook_Click
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần chỉnh sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BtnUpdateBook_Click(sender, e);
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            // View book details or statistics
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách để xem chi tiết.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBooks.SelectedRows[0];
            string title = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "N/A";
            string author = row.Cells["Tác giả"]?.Value?.ToString() ?? "N/A";
            string category = row.Cells["Danh mục"]?.Value?.ToString() ?? "N/A";
            string total = row.Cells["Tổng số"]?.Value?.ToString() ?? "0";
            string available = row.Cells["Còn lại"]?.Value?.ToString() ?? "0";

            MessageBox.Show(
                $"Chi tiết sách:\n\n" +
                $"Tên sách: {title}\n" +
                $"Tác giả: {author}\n" +
                $"Thể loại: {category}\n" +
                $"Tổng số lượng: {total}\n" +
                $"Số lượng còn lại: {available}",
                "Chi tiết sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Button4_Click(object? sender, EventArgs e)
        {
            // Search for books by title in Tab 2
            if (dgvBooks.DataSource is not DataTable dt) return;

            string searchText = (txtbookname?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvBooks.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã sách"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvBooks.DataSource = filtered;
            }
            catch
            {
                dgvBooks.DataSource = dt.Clone();
            }
        }

        private void ComboBox5_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter books by category in Tab 2
            if (dgvBooks.DataSource is not DataTable dt) return;

            string category = (comboBox5?.SelectedItem?.ToString() ?? "").Trim();
            if (string.IsNullOrEmpty(category) || category == "All")
            {
                dgvBooks.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Danh mục"]?.ToString() ?? "").Equals(category, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvBooks.DataSource = filtered;
            }
            catch
            {
                dgvBooks.DataSource = dt.Clone();
            }
        }

        private void ComboBox6_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter books by author in Tab 2
            if (dgvBooks.DataSource is not DataTable dt) return;

            string author = (comboBox6?.SelectedItem?.ToString() ?? "").Trim();
            if (string.IsNullOrEmpty(author) || author == "All")
            {
                dgvBooks.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tác giả"]?.ToString() ?? "").ToLower().Contains(author.ToLower())
                ).CopyToDataTable();

                dgvBooks.DataSource = filtered;
            }
            catch
            {
                dgvBooks.DataSource = dt.Clone();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 3: Borrowing Records - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button5_Click(object? sender, EventArgs e)
        {
            // Search for borrowing records by title
            if (dgvBorrowing.DataSource is not DataTable dt) return;

            string searchText = (txtbookname?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvBorrowing.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Tên người gửi"]?.ToString() ?? "").ToLower().Contains(searchText)
                ).CopyToDataTable();

                dgvBorrowing.DataSource = filtered;
            }
            catch
            {
                dgvBorrowing.DataSource = dt.Clone();
            }
        }

        private void ComboBox3_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter borrowing records by category or status
            if (dgvBorrowing.DataSource is not DataTable dt) return;

            string status = (comboBox3?.SelectedItem?.ToString() ?? "").Trim();
            if (string.IsNullOrEmpty(status) || status == "All")
            {
                dgvBorrowing.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Trạng thái"]?.ToString() ?? "").Equals(status, StringComparison.OrdinalIgnoreCase) ||
                    (row["Danh mục"]?.ToString() ?? "").Equals(status, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvBorrowing.DataSource = filtered;
            }
            catch
            {
                dgvBorrowing.DataSource = dt.Clone();
            }
        }

        private void ComboBox4_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter borrowing records by author or another attribute
            if (dgvBorrowing.DataSource is not DataTable dt) return;

            string author = (comboBox4?.SelectedItem?.ToString() ?? "").Trim();
            if (string.IsNullOrEmpty(author) || author == "All")
            {
                dgvBorrowing.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tác giả"]?.ToString() ?? "").ToLower().Contains(author.ToLower())
                ).CopyToDataTable();

                dgvBorrowing.DataSource = filtered;
            }
            catch
            {
                dgvBorrowing.DataSource = dt.Clone();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 4: History - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button7_Click(object? sender, EventArgs e)
        {
            // Search for history records by title
            if (dgvHistory.DataSource is not DataTable dt) return;

            string searchText = (txtbookname?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvHistory.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Tên người gửi"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã yêu cầu"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvHistory.DataSource = filtered;
            }
            catch
            {
                dgvHistory.DataSource = dt.Clone();
            }
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            // Additional history action - export or clear or view statistics
            if (dgvHistory.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu lịch sử để báo cáo.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalRecords = dt.Rows.Count;
            MessageBox.Show(
                $"Báo cáo lịch sử:\n\n" +
                $"Tổng số giao dịch: {totalRecords}",
                "Báo cáo lịch sử", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

