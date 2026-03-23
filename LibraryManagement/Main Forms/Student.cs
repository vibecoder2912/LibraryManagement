using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagement
{
    public partial class Student : Form
    {
        private readonly string _username;
        private int _userId;

        public Student(string username)
        {
            InitializeComponent();
            _username = username;

            btnBorrow.Click += BtnMuon_Click;
            btnReturn.Click += BtnTra_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvborrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAvailable.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvAvailable, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvborrowed.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvborrowed, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            dgvborrowed.CellFormatting += (s, e) => RoleFormHelper.FormatBorrowedRow(dgvborrowed, e);

            // Add Hi
        }

        private void Student_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Use CurrentUserId from AppConfig (set during login) instead of DatabaseHelper
                _userId = AppConfig.CurrentUserId;
                if (_userId == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy thông tin người dùng.\n" +
                        "Vui lòng liên hệ quản trị viên (thủ thư) để được hỗ trợ.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                this.Text = $"Sinh viên - {_username}";

                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnMuon_Click(object? sender, EventArgs e)
        {
            if (dgvAvailable.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần mượn từ tab 'Sách có sẵn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvAvailable.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["BookID"].Value);
            string bookTitle = row.Cells["Title"]?.Value?.ToString() ?? "";

            using var form = new FormBorrowInput(bookTitle);
            if (form.ShowDialog() != DialogResult.OK)
                return;

            int quantity = form.Quantity;

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.SubmitRequestAsync(
                    bookId: bookId,
                    requestType: "Muon",
                    description: null,
                    requestedTitle: null,
                    requestedAuthor: null,
                    requestedCategory: null,
                    requestedQuantity: quantity);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string successMsg = quantity == 1 
                    ? "Mượn sách thành công (Duyệt tự động)!" 
                    : "Yêu cầu mượn sách đã gửi. Chờ duyệt từ thủ thư.";
                MessageBox.Show(successMsg, "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnTra_Click(object? sender, EventArgs e)
        {
            if (dgvborrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvborrowed.SelectedRows[0];
            int requestId = 0;
            string bookTitle = "";

            // Extract RequestID and BookTitle from grid
            if (dgvborrowed.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dgvborrowed.Columns.Contains("Title"))
                bookTitle = row.Cells["Title"]?.Value?.ToString() ?? "Unknown";

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu cho mục này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm return
            var result = MessageBox.Show(
                $"Xác nhận trả sách: {bookTitle}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var apiResult = await apiClient.ApproveRequestAsync(requestId);

                if (!apiResult.Success)
                {
                    MessageBox.Show($"Lỗi trả sách:\n{apiResult.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Sách đã được trả thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh both grids
                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trả sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void đôiMâtKhâuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePassword(_username))
            {
                changeForm.ShowDialog(this);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 1: Available Books - Filter & Search Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            string searchText = txtsearch.Text.Trim().ToLower();
            if (dgvAvailable.DataSource is not DataTable dt) return;

            var filtered = dt.AsEnumerable().Where(row =>
                (row["Title"]?.ToString() ?? "").ToLower().Contains(searchText)
            ).CopyToDataTable();

            dgvAvailable.DataSource = filtered;
        }

        private void CbCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbcategory.SelectedItem == null || dgvAvailable.DataSource is not DataTable dt) return;

            string selectedCategory = cbcategory.SelectedItem.ToString() ?? "";
            var filtered = dt.AsEnumerable().Where(row =>
                (row["Category"]?.ToString() ?? "").Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
            ).CopyToDataTable();

            dgvAvailable.DataSource = filtered;
        }

        private void CbAuthor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbauthor.SelectedItem == null || dgvAvailable.DataSource is not DataTable dt) return;

            string selectedAuthor = cbauthor.SelectedItem.ToString() ?? "";
            var filtered = dt.AsEnumerable().Where(row =>
                (row["Author"]?.ToString() ?? "").Equals(selectedAuthor, StringComparison.OrdinalIgnoreCase)
            ).CopyToDataTable();

            dgvAvailable.DataSource = filtered;
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 2: Borrowed Books - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button2_Click(object? sender, EventArgs e)
        {
            string searchText = textBox16.Text.Trim().ToLower();
            if (dgvborrowed.DataSource is not DataTable dt) return;

            var filtered = dt.AsEnumerable().Where(row =>
                (row["Title"]?.ToString() ?? "").ToLower().Contains(searchText)
            ).CopyToDataTable();

            dgvborrowed.DataSource = filtered;
        }

        private void ComboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cb.SelectedItem == null || dgvborrowed.DataSource is not DataTable dt) return;

            string selectedCategory = cb.SelectedItem.ToString() ?? "";
            var filtered = dt.AsEnumerable().Where(row =>
                (row["Category"]?.ToString() ?? "").Equals(selectedCategory, StringComparison.OrdinalIgnoreCase)
            ).CopyToDataTable();

            dgvborrowed.DataSource = filtered;
        }

        private void ComboBox2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbtacgia2.SelectedItem == null || dgvborrowed.DataSource is not DataTable dt) return;

            string selectedAuthor = cbtacgia2.SelectedItem.ToString() ?? "";
            var filtered = dt.AsEnumerable().Where(row =>
                (row["Author"]?.ToString() ?? "").Equals(selectedAuthor, StringComparison.OrdinalIgnoreCase)
            ).CopyToDataTable();

            dgvborrowed.DataSource = filtered;
        }

        private async void Button3_Click(object? sender, EventArgs e)
        {
            if (dgvborrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần gia hạn từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvborrowed.SelectedRows[0];
            int requestId = 0;
            string bookTitle = "";
            int bookId = 0;

            if (dgvborrowed.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dgvborrowed.Columns.Contains("Title"))
                bookTitle = row.Cells["Title"]?.Value?.ToString() ?? "Unknown";
            if (dgvborrowed.Columns.Contains("BookID"))
                bookId = Convert.ToInt32(row.Cells["BookID"]?.Value ?? 0);

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu cho mục này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Xác nhận gia hạn mượn: {bookTitle}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var apiResult = await apiClient.SubmitRequestAsync(
                    bookId, "GiaHan", null, null, null, null, 1);

                if (!apiResult.Success)
                {
                    MessageBox.Show($"Lỗi gia hạn:\n{apiResult.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(apiResult.Message ?? "Yêu cầu gia hạn đã được gửi!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gia hạn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 3: History - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button1_Click(object? sender, EventArgs e)
        {
            string searchText = textBox15.Text.Trim().ToLower();
            if (dgvhistory.DataSource is not DataTable dt) return;

            var filtered = dt.AsEnumerable().Where(row =>
                (row["Title"]?.ToString() ?? "").ToLower().Contains(searchText)
            ).CopyToDataTable();

            dgvhistory.DataSource = filtered;
        }
    }
}

