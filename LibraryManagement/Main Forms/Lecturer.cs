using LibraryManagement.Main_Forms;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class Lecturer : Form
    {
        private readonly string _username;
        private int _userId;

        // Cache original DataTables for filtering
        private DataTable? _originalAvailableBooks = null;
        private DataTable? _originalBorrowedBooks = null;
        private DataTable? _originalHistory = null;

        public Lecturer(string username)
        {
            InitializeComponent();
            _username = username;

            this.Load += Lecturer_Load;
            btnBorrow.Click += BtnMuon_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvborrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvhistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAvailable.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvAvailable, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvborrowed.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvborrowed, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvhistory.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvhistory, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            dgvborrowed.CellFormatting += (s, e) => RoleFormHelper.FormatBorrowedRow(dgvborrowed, e);

            // Wire up button if it exists in Designer
            var btnRequestBook = this.Controls.Find("btnRequestBook", true).FirstOrDefault() as Button;
            if (btnRequestBook != null)
            {
                btnRequestBook.Click += BtnRequestBook_Click;
            }
        }

        private async void Lecturer_Load(object? sender, EventArgs e)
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

                this.Text = $"Giảng viên - {_username}";

                // Load data and cache for filtering (properly await async calls)
                await RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                _originalAvailableBooks = (dgvAvailable.DataSource as DataTable)?.Copy();

                await RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);
                _originalBorrowedBooks = (dgvborrowed.DataSource as DataTable)?.Copy();

                // Populate comboboxes now that data is loaded
                PopulateTab1Filters();
                PopulateTab2Filters();
                PopulateTab4Filters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  COMBOBOX POPULATION METHODS
        // ════════════════════════════════════════════════════════════

        private void PopulateTab1Filters()
        {
            // Populate category and author comboboxes for Tab 1 (Available Books)
            RoleFormHelper.PopulateComboBoxFromGrid(cbcategory, dgvAvailable, "Danh mục");
            RoleFormHelper.PopulateComboBoxFromGrid(cbauthor, dgvAvailable, "Tác giả");
        }

        private void PopulateTab2Filters()
        {
            // Populate category and author comboboxes for Tab 2 (Borrowed Books)
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox2, dgvborrowed, "Danh mục");
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox4, dgvborrowed, "Tác giả");
        }

        private void PopulateTab3Filters()
        {
            // Tab 3 (History) filters already handled by existing ComboBox1_SelectedIndexChanged and CbRequest_SelectedIndexChanged handlers
            // No need to populate here - existing handlers work correctly
        }

        private void PopulateTab4Filters()
        {
            // Initialize Tab 4 (Yêu cầu sách) controls
            // Auto-populate request date with today's date
            try
            {
                if (textBox17 != null)
                {
                    textBox17.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    textBox17.ReadOnly = true;
                }

                // Clear other input fields by finding them
                var textBox21Control = this.Controls.Find("textBox21", true).FirstOrDefault() as TextBox;
                var textBox20Control = this.Controls.Find("textBox20", true).FirstOrDefault() as TextBox;
                var numericControl = this.Controls.Find("numericUpDown1", true).FirstOrDefault() as NumericUpDown;
                
                if (textBox21Control != null) textBox21Control.Text = "";
                if (textBox20Control != null) textBox20Control.Text = "";
                if (numericControl != null) numericControl.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo tab yêu cầu sách:\n{ex.Message}", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            int bookId = Convert.ToInt32(row.Cells["Mã sách"].Value);
            string bookTitle = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "";

            using var form = new FormBorrowInput(bookTitle);
            if (form.ShowDialog() != DialogResult.OK)
                return;

            int quantity = form.Quantity;

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.SubmitRequestAsync(
                    bookId, "Muon", null, null, null, null, quantity);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Yêu cầu mượn sách đã gửi. Chờ duyệt từ thủ thư.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                await RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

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
            if (dgvborrowed.Columns.Contains("Mã yêu cầu"))
                requestId = Convert.ToInt32(row.Cells["Mã yêu cầu"].Value);
            if (dgvborrowed.Columns.Contains("Tiêu đề"))
                bookTitle = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "Unknown";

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
                await RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                await RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trả sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnExtend_Click(object? sender, EventArgs e)
        {
            if (dgvborrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần gia hạn từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvborrowed.SelectedRows[0];

            int bookId = 0;
            string bookTitle = "";

            if (dgvborrowed.Columns.Contains("Mã sách"))
                bookId = Convert.ToInt32(row.Cells["Mã sách"].Value);
            if (dgvborrowed.Columns.Contains("Tiêu đề"))
                bookTitle = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "Unknown";

            if (bookId == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin sách cho mục này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.SubmitRequestAsync(
                    bookId, "GiaHan", null, null, null, null, 1);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi gửi yêu cầu gia hạn:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message ?? "Yêu cầu gia hạn đã được gửi thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu gia hạn:\n{ex.Message}", "Lỗi",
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
            // Search for available books by title
            if (dgvAvailable.DataSource is not DataTable dt) return;

            string searchText = (txtsearch?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvAvailable.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã sách"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvAvailable.DataSource = filtered;
            }
            catch
            {
                dgvAvailable.DataSource = dt.Clone();
            }
        }

        private void CbCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalAvailableBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", cbcategory.SelectedItem?.ToString() ?? "" },
                { "Tác giả", cbauthor.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvAvailable, _originalAvailableBooks, filterCriteria);
        }

        private void CbAuthor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalAvailableBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", cbcategory.SelectedItem?.ToString() ?? "" },
                { "Tác giả", cbauthor.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvAvailable, _originalAvailableBooks, filterCriteria);
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 2: Borrowed Books - Actions & Filters (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button1_Click(object? sender, EventArgs e)
        {
            // Search for borrowed books by title
            if (dgvborrowed.DataSource is not DataTable dt) return;

            string searchText = (txtsearch?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvborrowed.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã sách"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvborrowed.DataSource = filtered;
            }
            catch
            {
                dgvborrowed.DataSource = dt.Clone();
            }
        }

        private void ComboBox2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalBorrowedBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) for borrowed books - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox2.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox3.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvborrowed, _originalBorrowedBooks, filterCriteria);
        }

        private void ComboBox3_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalBorrowedBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) for borrowed books - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox2.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox3.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvborrowed, _originalBorrowedBooks, filterCriteria);
        }

        private async void BtnGiaHan_Click(object? sender, EventArgs e)
        {
            // "Gia Hạn" (Extend Borrow Date) functionality
            if (dgvborrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần gia hạn từ tab 'Sách đang mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvborrowed.SelectedRows[0];
            int requestId = 0;
            string bookTitle = "";

            if (dgvborrowed.Columns.Contains("Mã yêu cầu"))
                requestId = Convert.ToInt32(row.Cells["Mã yêu cầu"]?.Value ?? 0);
            if (dgvborrowed.Columns.Contains("Tiêu đề"))
                bookTitle = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "";

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin yêu cầu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn muốn gia hạn sách '{bookTitle}'?\n\n" +
                "Sách sẽ được gia hạn thêm 30 ngày.",
                "Gia hạn sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var apiResult = await apiClient.SubmitRequestAsync(
                    0, "GiaHan", null, null, null, null, 1);

                if (!apiResult.Success)
                {
                    MessageBox.Show($"Lỗi khi gia hạn sách:\n{apiResult.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Yêu cầu gia hạn đã được gửi thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RoleFormHelper.LoadBorrowedBooks(dgvborrowed, _userId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi gia hạn sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 3: History - Search & Filter Handlers (NEW)
        // ════════════════════════════════════════════════════════════

        private void Button2_Click(object? sender, EventArgs e)
        {
            // Search for history records by title
            if (dgvhistory.DataSource is not DataTable dt) return;

            string searchText = (txtsearch?.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                dgvhistory.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Tiêu đề"]?.ToString() ?? "").ToLower().Contains(searchText) ||
                    (row["Mã sách"]?.ToString() ?? "").Contains(searchText)
                ).CopyToDataTable();

                dgvhistory.DataSource = filtered;
            }
            catch
            {
                dgvhistory.DataSource = dt.Clone();
            }
        }

        private void ComboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Filter history by category
            if (dgvhistory.DataSource is not DataTable dt) return;

            string category = (comboBox1?.SelectedItem?.ToString() ?? "").Trim();
            if (string.IsNullOrEmpty(category) || category == "All")
            {
                dgvhistory.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Danh mục"]?.ToString() ?? "").Equals(category, StringComparison.OrdinalIgnoreCase)
                ).CopyToDataTable();

                dgvhistory.DataSource = filtered;
            }
            catch
            {
                dgvhistory.DataSource = dt.Clone();
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TAB 4: Request Books - Submit Request Handler (NEW)
        // ════════════════════════════════════════════════════════════

        private async void BtnRequest_Click(object? sender, EventArgs e)
        {
            // Allow lecturer to submit book requests (add new books, request specific books)
            // Note: comboBox3 is in Tab 4 (Yêu cầu sách tab), contains "Thêm sách" or "Tái bản"
            string requestType = (comboBox3?.SelectedItem?.ToString() ?? "").Trim();
            
            if (string.IsNullOrEmpty(requestType))
            {
                MessageBox.Show("Vui lòng chọn loại yêu cầu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                switch (requestType)
                {
                    case "Thêm sách":
                    case "ThemSachMoi":
                        await SubmitNewBookRequestAsync();
                        break;
                    case "Tái bản":
                    case "TaiBan":
                        await SubmitReimprintRequestAsync();
                        break;
                    default:
                        MessageBox.Show("Loại yêu cầu không được hỗ trợ.", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT YÊU CẦU SÁCH (Thêm mới hoặc Tái bản)
        // ════════════════════════════════════════════════════════════
        private async void BtnRequestBook_Click(object? sender, EventArgs e)
        {
            // Show dialog to request a new book
            using var form = new FormRequestNewBook();
            if (form.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                int bookId = 0;

                // Check if book exists in the loaded available books
                if (dgvAvailable.DataSource is DataTable availableBooks)
                {
                    var rows = availableBooks.Select(
                        $"[Tiêu đề] = '{form.BookTitle.Replace("'", "''")}' AND [Tác giả] = '{form.BookAuthor.Replace("'", "''")}'");
                    if (rows.Length > 0)
                    {
                        bookId = Convert.ToInt32(rows[0]["Mã sách"]);
                    }
                }

                if (bookId > 0)
                {
                    // Book exists - ask if want to reprint
                    var choice = MessageBox.Show(
                        $"Sách \"{form.BookTitle}\" đã có trong thư viện.\n" +
                        "Bạn có muốn yêu cầu tái bản không?",
                        "Sách đã tồn tại",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (choice == DialogResult.Yes)
                    {
                        // Submit reprint request
                        var apiClient = new LibraryManagement.Services.ApiClient();
                        var result = await apiClient.SubmitRequestAsync(
                            bookId, "TaiBan", null, null, null, null, form.RequestedQuantity);

                        if (!result.Success)
                        {
                            MessageBox.Show($"Lỗi xử lý yêu cầu tái bản:\n{result.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        MessageBox.Show(result.Message ?? "Yêu cầu tái bản đã được gửi!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Book doesn't exist - submit add new book request
                    var apiClient = new LibraryManagement.Services.ApiClient();
                    var result = await apiClient.SubmitRequestAsync(
                        null, "ThemSachMoi", null, form.BookTitle, form.BookAuthor, form.BookCategory,
                        form.RequestedQuantity);

                    if (!result.Success)
                    {
                        MessageBox.Show($"Lỗi xử lý yêu cầu sách mới:\n{result.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show(result.Message ?? "Yêu cầu thêm sách mới đã được gửi!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Refresh data
                await RoleFormHelper.LoadAvailableBooks(dgvAvailable);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xử lý yêu cầu sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbRequest_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Handle request type selection - show/hide relevant fields
            string requestType = (cbrequest?.SelectedItem?.ToString() ?? "").Trim();
            
            // Show relevant UI elements based on request type
            MessageBox.Show($"Loại yêu cầu được chọn: {requestType}\n\n" +
                            "Vui lòng điền thông tin yêu cầu và nhấn 'Gửi yêu cầu'.",
                            "Lựa chọn loại yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task SubmitNewBookRequestAsync()
        {
            // Submit "ThemSachMoi" (Add New Book) request
            string title = (txtTitle?.Text ?? "").Trim();
            string author = (txtAuthor?.Text ?? "").Trim();
            string category = (txtCategory?.Text ?? "").Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Vui lòng nhập tên sách và tác giả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.SubmitRequestAsync(
                    null, "ThemSachMoi", null, title, author, category, 1);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi gửi yêu cầu thêm sách:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message ?? "Yêu cầu đã được gửi thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear input fields
                if (txtTitle != null) txtTitle.Text = "";
                if (txtAuthor != null) txtAuthor.Text = "";
                if (txtCategory != null) txtCategory.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu thêm sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SubmitReimprintRequestAsync()
        {
            // Submit "TaiBan" (Reprint) request
            string title = (txtTitle?.Text ?? "").Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Vui lòng nhập tên sách cần tái bản.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var apiClient = new LibraryManagement.Services.ApiClient();
                var result = await apiClient.SubmitRequestAsync(
                    null, "TaiBan", null, title, null, null, 1);

                if (!result.Success)
                {
                    MessageBox.Show($"Lỗi gửi yêu cầu tái bản:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message ?? "Yêu cầu tái bản đã được gửi thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear input fields
                if (txtTitle != null) txtTitle.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu tái bản:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


