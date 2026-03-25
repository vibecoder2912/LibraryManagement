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

        // Cache original DataTables for filtering
        private DataTable? _originalPendingRequests = null;
        private DataTable? _originalBooks = null;
        private DataTable? _originalBorrowingRecords = null;
        private DataTable? _originalHistory = null;

        // Control name mappings from Designer to code
        private DataGridView dgvyccd => dataGridView1;
        private DataGridView dgvBooks => dgvbook;
        private DataGridView dgvBorrowing => dataGridView2;
        private DataGridView dgvHistory => dgvhistory;
        
        // Inline editing state for books
        private bool _isBookEditMode = false;
        private int _currentEditingBookId = 0;

        public Librarian(string username)
        {
            InitializeComponent();
            _username = username;

            this.Load += Librarian_Load;
            btnApprove.Click += BtnDuyet_Click;
            btnReject.Click += BtnTuChoi_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            // Set grid selection modes (ideally these should be set in Designer)
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvbook.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvhistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Wire up grid selection events to populate detail pane
            // Tab 1: Pending Requests - fetch fresh data from API
            dataGridView1.SelectionChanged += async (s, e) =>
            {
                if (dataGridView1.SelectedRows.Count > 0 && int.TryParse(dataGridView1.SelectedRows[0].Cells["Mã yêu cầu"].Value?.ToString(), out int requestId))
                {
                    await RoleFormHelper.PopulateRequestDetailFromApiAsync(requestId, txtbookid, txtusername, txtbookname, txtAuthor, txtCategory, txtrequest, txtRequestDate, txtSoluong, txtrole);
                }
            };
            
            // Tab 2: Books - fetch fresh data from API
            dgvbook.SelectionChanged += async (s, e) =>
            {
                if (dgvbook.SelectedRows.Count > 0 && int.TryParse(dgvbook.SelectedRows[0].Cells["Mã sách"].Value?.ToString(), out int bookId))
                {
                    await RoleFormHelper.PopulateBookDetailFromApiAsync(bookId, txtbookid, txtbookname, txtAuthor, txtCategory);
                }
            };
            
            // Tab 3: Borrowing Records - use existing PopulateDetailFromGrid
            dataGridView2.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView2, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, null, txtSoluong);
            
            // Tab 4: History - use existing PopulateDetailFromGrid
            dgvhistory.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvhistory, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, null, txtSoluong);

            // Add search/filter UI to each tab
            RoleFormHelper.AddSearchBar(tabPage1, dataGridView1);
            RoleFormHelper.AddSearchBar(tabPage2, dgvbook);
            RoleFormHelper.AddSearchBar(tabPage3, dataGridView2);
            RoleFormHelper.AddSearchBar(tabPage4, dgvhistory);
        }

        private async void Librarian_Load(object? sender, EventArgs e)
        {
            try
            {
                // Use CurrentUserId from AppConfig (set during login) instead of DatabaseHelper
                _userId = AppConfig.CurrentUserId;

                this.Text = $"Thủ thư - {_username}";

                // Load data and cache for filtering (properly await async calls)
                await LoadPendingRequests();
                await LoadBooks();
                await LoadBorrowingBooks();
                await LoadHistory();

                // Check availability and highlight unavailable books in pending requests
                RoleFormHelper.CheckAndHighlightUnavailableBooks(dgvyccd, dgvBooks);

                // Populate comboboxes now that data is loaded
                PopulateTab1Filters();
                PopulateTab2Filters();
                PopulateTab3Filters();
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
            // Populate request type and category comboboxes for Tab 1 (Pending Requests)
            RoleFormHelper.PopulateComboBoxFromGrid(cbrequest, dgvyccd, "Loại yêu cầu");
            RoleFormHelper.PopulateComboBoxFromGrid(cbrole, dgvyccd, "Danh mục");
        }

        private void PopulateTab2Filters()
        {
            // Populate category and author comboboxes for Tab 2 (Books Management)
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox5, dgvbook, "Danh mục");
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox6, dgvbook, "Tác giả");
        }

        private void PopulateTab3Filters()
        {
            // Populate category and author comboboxes for Tab 3 (Borrowing Records)
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox3, dgvBorrowing, "Danh mục");
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox4, dgvBorrowing, "Tác giả");
        }

        private void PopulateTab4Filters()
        {
            // Populate category and author comboboxes for Tab 4 (History)
            if (dgvhistory?.DataSource is not DataTable) return;
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox1, dgvhistory, "Danh mục");
            RoleFormHelper.PopulateComboBoxFromGrid(comboBox2, dgvhistory, "Tác giả");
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

            // Safe extraction with fallback logic
            if (dgvyccd.Columns.Contains("Mã yêu cầu"))
            {
                var cellValue = row.Cells["Mã yêu cầu"].Value;
                if (cellValue != null && int.TryParse(cellValue.ToString(), out int id))
                    requestId = id;
            }

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu hợp lệ.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var apiClient = new ApiClient();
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

            // Safe extraction with fallback logic
            if (dgvyccd.Columns.Contains("Mã yêu cầu"))
            {
                var cellValue = row.Cells["Mã yêu cầu"].Value;
                if (cellValue != null && int.TryParse(cellValue.ToString(), out int id))
                    requestId = id;
            }

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu hợp lệ.", "Lỗi",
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
        //  NÚT THÊM SÁCH (btnAddBook) - INLINE EDITING
        // ════════════════════════════════════════════════════════════
        private async void BtnAddBook_Click(object? sender, EventArgs e)
        {
            // Clear the right panel and enter edit mode for new book
            txtbookid.Clear();
            txtbookname.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtSoluong.Clear();
            dgvBooks.ClearSelection();
            
            _currentEditingBookId = 0;
            EnterBookEditMode(isNewBook: true);
            
            // Focus on first field for user input
            txtbookname.Focus();
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT CẬP NHẬT SÁCH (btnUpdateBook) - INLINE EDITING
        // ════════════════════════════════════════════════════════════
        private async void BtnUpdateBook_Click(object? sender, EventArgs e)
        {
            if (!_isBookEditMode)
            {
                // Enter edit mode for selected book
                if (dgvBooks.SelectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn một sách để cập nhật!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvBooks.SelectedRows[0];
                if (int.TryParse(selectedRow.Cells[0].Value?.ToString(), out int bookId))
                {
                    _currentEditingBookId = bookId;
                    EnterBookEditMode(isNewBook: false);
                    txtbookname.Focus();
                }
                return;
            }

            // Save changes
            try
            {
                string title = txtbookname.Text.Trim();
                string author = txtAuthor.Text.Trim();
                string category = txtCategory.Text.Trim();
                
                if (!int.TryParse(txtSoluong.Text.Trim(), out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Số lượng phải là số dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(category))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var apiClient = new ApiClient();
                dynamic result;

                if (_currentEditingBookId == 0)
                {
                    // Add new book
                    result = await apiClient.AddBookAsync(title, author, category, quantity);
                    if (result.Success)
                    {
                        MessageBox.Show(
                            $"Thêm sách thành công!\n\nTiêu đề: {title}\nTác giả: {author}",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Update existing book
                    result = await apiClient.UpdateBookAsync(_currentEditingBookId, title, author, category, quantity);
                    if (result.Success)
                    {
                        MessageBox.Show(
                            $"Cập nhật sách thành công!\n\nTiêu đề: {title}\nTác giả: {author}",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }

                if (!result.Success)
                {
                    MessageBox.Show(
                        $"Lỗi: {result.Message}",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                ExitBookEditMode();
                await LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HELPER METHODS FOR BOOK INLINE EDITING
        // ════════════════════════════════════════════════════════════
        private void EnterBookEditMode(bool isNewBook)
        {
            _isBookEditMode = true;
            
            // Enable editing of book fields
            txtbookname.ReadOnly = false;
            txtAuthor.ReadOnly = false;
            txtCategory.ReadOnly = false;
            txtSoluong.ReadOnly = false;
                        
            // Update button text and color to indicate save action
            if (button1 != null)
            {
                button1.Text = "Lưu";
                button1.BackColor = Color.LightGreen;
            }
        }

        private void ExitBookEditMode()
        {
            _isBookEditMode = false;
            _currentEditingBookId = 0;
            
            // Disable editing of book fields
            txtbookid.ReadOnly = true;
            txtbookname.ReadOnly = true;
            txtAuthor.ReadOnly = true;
            txtCategory.ReadOnly = true;
            txtSoluong.ReadOnly = true;
            
            // Restore button text and color
            if (button1 != null)
            {
                button1.Text = "Cập nhật";
                button1.BackColor = SystemColors.Control;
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
                // Cache original pending requests data for filtering
                _originalPendingRequests = (dgvyccd.DataSource as DataTable)?.Copy();

                // Populate filter comboboxes after loading data
                if (dgvyccd.DataSource is DataTable dt && dt.Rows.Count > 0)
                {
                    RoleFormHelper.PopulateComboBoxFromGrid(cbrequest, dgvyccd, "Loại yêu cầu");
                    RoleFormHelper.PopulateComboBoxFromGrid(cbrole, dgvyccd, "Danh mục");
                }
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
                // Cache original books data for filtering
                _originalBooks = (dgvBooks.DataSource as DataTable)?.Copy();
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
                // Cache original borrowing records data for filtering
                _originalBorrowingRecords = (dgvBorrowing.DataSource as DataTable)?.Copy();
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
                // Cache original history data for filtering
                _originalHistory = (dgvHistory.DataSource as DataTable)?.Copy();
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
            // Filter pending requests by book category
            if (dgvyccd.DataSource is not DataTable dt) return;

            string category = (cbrole?.SelectedItem?.ToString()?.Trim() ?? "");
            if (string.IsNullOrEmpty(category) || category == "All")
            {
                dgvyccd.DataSource = dt;
                return;
            }

            try
            {
                var filtered = dt.AsEnumerable().Where(row =>
                    (row["Danh mục"]?.ToString() ?? "").Equals(category, StringComparison.OrdinalIgnoreCase)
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
            if (_originalBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) for books - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox5.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox6.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvBooks, _originalBooks, filterCriteria);
        }

        private void ComboBox6_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalBooks == null) return;
            // Apply combined filter: category AND author (with AND logic) for books - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox5.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox6.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvBooks, _originalBooks, filterCriteria);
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
            if (_originalBorrowingRecords == null) return;
            // Apply combined filter: category AND author (with AND logic) for borrowing records - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox3.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox4.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvBorrowing, _originalBorrowingRecords, filterCriteria);
        }

        private void ComboBox4_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_originalBorrowingRecords == null) return;
            // Apply combined filter: category AND author (with AND logic) for borrowing records - using original cached data
            var filterCriteria = new Dictionary<string, string>
            {
                { "Danh mục", comboBox3.SelectedItem?.ToString() ?? "" },
                { "Tác giả", comboBox4.SelectedItem?.ToString() ?? "" }
            };
            RoleFormHelper.ApplyCombinedFilterFromSource(dgvBorrowing, _originalBorrowingRecords, filterCriteria);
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

        private void logouttsmi_Click(object sender, EventArgs e)
        {

        }
    }
}

