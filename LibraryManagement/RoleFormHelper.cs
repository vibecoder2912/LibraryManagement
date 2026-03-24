using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LibraryManagement.Services;

namespace LibraryManagement
{
    /// <summary>
    /// Shared helper methods for role-based forms (Student, Lecturer, Librarian, Admin)
    /// Provides common UI operations and API calls for all forms
    /// </summary>
    public static class RoleFormHelper
    {
        private static readonly ApiClient _apiClient = new();
        private static readonly DiagnosticLogger _logger = new("RoleFormHelper.log");

        /// <summary>
        /// Handle user logout - clear authentication and close role form
        /// LoginScreen will automatically show again via FormClosed event handler
        /// </summary>
        public static void Logout(Form form)
        {
            try
            {
                var confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn đăng xuất?",
                    "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                _logger.Log("[LOGOUT] User logging out");
                
                // Close current role form - FormClosed handler will show LoginScreen again
                form.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("[LOGOUT] Error during logout", ex);
                MessageBox.Show($"Lỗi đăng xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Populate detail fields from selected DataGridView row
        /// </summary>
        public static void PopulateDetailFromGrid(DataGridView grid, TextBox txtBookId, TextBox txtTitle,
            TextBox txtAuthor, TextBox txtCategory, TextBox txtBorrowDate, TextBox txtReturnDate, TextBox txtStatus)
        {
            try
            {
                if (grid.SelectedRows.Count == 0)
                {
                    ClearDetailFields(txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
                    return;
                }

                var row = grid.SelectedRows[0];
                txtBookId.Text = row.Cells["Mã sách"]?.Value?.ToString() ?? "";
                txtTitle.Text = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "";
                txtAuthor.Text = row.Cells["Tác giả"]?.Value?.ToString() ?? "";
                txtCategory.Text = row.Cells["Danh mục"]?.Value?.ToString() ?? "";
                txtBorrowDate.Text = row.Cells["Ngày mượn"]?.Value?.ToString() ?? "";
                txtReturnDate.Text = row.Cells["Ngày trả"]?.Value?.ToString() ?? "";
                txtStatus.Text = row.Cells["Trạng thái"]?.Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                _logger.LogError("[PopulateDetailFromGrid] Error populating details", ex);
            }
        }

        /// <summary>
        /// Clear all detail text fields
        /// </summary>
        private static void ClearDetailFields(TextBox txtBookId, TextBox txtTitle, TextBox txtAuthor,
            TextBox txtCategory, TextBox txtBorrowDate, TextBox txtReturnDate, TextBox txtStatus)
        {
            txtBookId.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtBorrowDate.Clear();
            txtReturnDate.Clear();
            txtStatus.Clear();
        }

        /// <summary>
        /// Format borrowed book rows (e.g., highlight overdue books)
        /// </summary>
        public static void FormatBorrowedRow(DataGridView grid, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.ColumnIndex < 0 || e.RowIndex < 0) return;

                var row = grid.Rows[e.RowIndex];
                var returnDateCell = row.Cells["Ngày trả"];

                if (returnDateCell?.Value is DateTime returnDate && DateTime.TryParse(returnDate.ToString(), out _))
                {
                    if (returnDate < DateTime.Now)
                    {
                        // Overdue book - highlight in red
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
                    }
                    else if ((returnDate - DateTime.Now).TotalDays <= 3)
                    {
                        // Due soon - highlight in yellow
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkGoldenrod;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[FormatBorrowedRow] Error formatting row", ex);
            }
        }

        /// <summary>
        /// Add a search/filter bar to a TabPage with DataGridView
        /// </summary>
        public static void AddSearchBar(TabPage tabPage, DataGridView grid)
        {
            try
            {
                var searchPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 40,
                    BackColor = System.Drawing.SystemColors.Control,
                    Padding = new Padding(5)
                };

                var lblSearch = new Label
                {
                    Text = "Search:",
                    AutoSize = true,
                    Top = 10,
                    Left = 5
                };

                var txtSearch = new TextBox
                {
                    Width = 300,
                    Top = 8,
                    Left = 70
                };

                // Attach search event
                txtSearch.TextChanged += (s, e) =>
                {
                    FilterDataGridView(grid, txtSearch.Text);
                };

                searchPanel.Controls.Add(lblSearch);
                searchPanel.Controls.Add(txtSearch);

                // Add at top (remove if already exists)
                if (tabPage.Controls.Count > 0 && tabPage.Controls[0].Name == "searchPanel")
                {
                    tabPage.Controls.RemoveAt(0);
                }
                tabPage.Controls.Add(searchPanel);
                tabPage.Controls.SetChildIndex(searchPanel, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError("[AddSearchBar] Error adding search bar", ex);
            }
        }

        /// <summary>
        /// Filter DataGridView by search text (case-insensitive, searches all columns)
        /// </summary>
        private static void FilterDataGridView(DataGridView grid, string searchText)
        {
            try
            {
                if (grid.DataSource is not System.Data.DataTable dt) return;

                var dv = new System.Data.DataView(dt);
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    grid.DataSource = dt;
                    return;
                }

                // Build filter expression - search across all columns
                var filters = new List<string>();
                foreach (System.Data.DataColumn col in dt.Columns)
                {
                    filters.Add($"[{col.ColumnName}] LIKE '%{searchText.Replace("'", "''")}%'");
                }

                dv.RowFilter = string.Join(" OR ", filters);
                grid.DataSource = dv;
            }
            catch (Exception ex)
            {
                _logger.LogError("[FilterDataGridView] Error filtering grid", ex);
            }
        }

        /// <summary>
        /// Load available books from API into DataGridView
        /// </summary>
        public static async Task LoadAvailableBooks(DataGridView grid)
        {
            try
            {
                grid.DataSource = null;
                var result = await _apiClient.GetBooksAsync(onlyAvailable: true);

                if (!result.Success)
                {
                    MessageBox.Show($"Error loading books:\n{result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null && result.Data.Count > 0)
                {
                    var dt = new System.Data.DataTable();
                    dt.Columns.Add("Mã sách", typeof(int));
                    dt.Columns.Add("Tiêu đề", typeof(string));
                    dt.Columns.Add("Tác giả", typeof(string));
                    dt.Columns.Add("Danh mục", typeof(string));
                    dt.Columns.Add("Tổng số", typeof(int));
                    dt.Columns.Add("Còn lại", typeof(int));

                    foreach (var book in result.Data)
                    {
                        dt.Rows.Add(book.BookID, book.Title, book.Author, book.Category, book.TotalQuantity, book.AvailableQuantity);
                    }

                    grid.DataSource = dt;
                    _logger.Log($"[LoadAvailableBooks] Loaded {result.Data.Count} available books");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadAvailableBooks] Error loading books", ex);
                MessageBox.Show($"Error loading books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load borrowed books from API into DataGridView for specific user
        /// </summary>
        public static async Task LoadBorrowedBooks(DataGridView grid, int userId)
        {
            try
            {
                grid.DataSource = null;
                var result = await _apiClient.GetMyRequestsAsync(status: 1); // Status 1 = Active/Borrowed

                if (!result.Success)
                {
                    MessageBox.Show($"Error loading borrowed books:\n{result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null && result.Data.Count > 0)
                {
                    var dt = new System.Data.DataTable();
                    dt.Columns.Add("Mã yêu cầu", typeof(int));
                    dt.Columns.Add("Mã sách", typeof(int));
                    dt.Columns.Add("Tiêu đề", typeof(string));
                    dt.Columns.Add("Tác giả", typeof(string));
                    dt.Columns.Add("Danh mục", typeof(string));
                    dt.Columns.Add("Ngày mượn", typeof(DateTime));
                    dt.Columns.Add("Hạn trả", typeof(DateTime));
                    dt.Columns.Add("Trạng thái", typeof(string));
                    dt.Columns.Add("Còn lại", typeof(string));

                    foreach (var request in result.Data)
                    {
                        // Calculate days remaining and overdue status
                        string statusDisplay = "Đúng hạn";
                        if (request.DueDate.HasValue)
                        {
                            int daysRemaining = (int)(request.DueDate.Value.Date - DateTime.Now.Date).TotalDays;
                            if (daysRemaining < 0)
                            {
                                statusDisplay = $"QUÁHẠN ({Math.Abs(daysRemaining)} ngày)";
                            }
                            else if (daysRemaining == 0)
                            {
                                statusDisplay = "Hôm nay là hạn";
                            }
                            else if (daysRemaining <= 3)
                            {
                                statusDisplay = $"Sắp hết ({daysRemaining} ngày)";
                            }
                            else
                            {
                                statusDisplay = $"Còn {daysRemaining} ngày";
                            }
                        }

                        dt.Rows.Add(
                            request.RequestID,
                            request.BookID ?? 0,
                            request.BookTitle,
                            request.BookAuthor,
                            request.BookCategory,
                            request.RequestDate,
                            request.DueDate ?? DateTime.MinValue,
                            request.Status,
                            statusDisplay
                        );
                    }

                    grid.DataSource = dt;
                    
                    // Apply red highlighting for overdue books
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        string status = row.Cells[8].Value?.ToString() ?? "";
                        if (status.Contains("QUÁHẠN"))
                        {
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                            row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
                        }
                        else if (status.Contains("Sắp hết"))
                        {
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                            row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkOrange;
                        }
                    }
                    
                    _logger.Log($"[LoadBorrowedBooks] Loaded {result.Data.Count} borrowed books for user {userId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadBorrowedBooks] Error loading borrowed books", ex);
                MessageBox.Show($"Error loading borrowed books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load all books (including borrowed) from API into DataGridView for Librarian
        /// </summary>
        public static async Task LoadAllBooks(DataGridView grid)
        {
            try
            {
                grid.DataSource = null;
                var result = await _apiClient.GetBooksAsync(onlyAvailable: false);

                if (!result.Success)
                {
                    MessageBox.Show($"Error loading books:\n{result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null && result.Data.Count > 0)
                {
                    var dt = new System.Data.DataTable();
                    dt.Columns.Add("Mã sách", typeof(int));
                    dt.Columns.Add("Tiêu đề", typeof(string));
                    dt.Columns.Add("Tác giả", typeof(string));
                    dt.Columns.Add("Danh mục", typeof(string));
                    dt.Columns.Add("Tổng số", typeof(int));
                    dt.Columns.Add("Còn lại", typeof(int));

                    foreach (var book in result.Data)
                    {
                        dt.Rows.Add(book.BookID, book.Title, book.Author, book.Category, book.TotalQuantity, book.AvailableQuantity);
                    }

                    grid.DataSource = dt;
                    _logger.Log($"[LoadAllBooks] Loaded {result.Data.Count} books");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadAllBooks] Error loading books", ex);
                MessageBox.Show($"Error loading books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load pending requests from API into DataGridView for Librarian
        /// </summary>
        public static async Task LoadPendingRequests(DataGridView grid)
        {
            try
            {
                grid.DataSource = null;
                var result = await _apiClient.GetPendingRequestsAsync();

                if (!result.Success)
                {
                    MessageBox.Show($"Error loading pending requests:\n{result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null && result.Data.Count > 0)
                {
                    var dt = new System.Data.DataTable();
                    dt.Columns.Add("Mã yêu cầu", typeof(int));
                    dt.Columns.Add("Tên người gửi", typeof(string));
                    dt.Columns.Add("Tiêu đề", typeof(string));
                    dt.Columns.Add("Tác giả", typeof(string));
                    dt.Columns.Add("Danh mục", typeof(string));
                    dt.Columns.Add("Loại yêu cầu", typeof(string));
                    dt.Columns.Add("Ngày yêu cầu", typeof(DateTime));
                    dt.Columns.Add("Trạng thái", typeof(string));
                    dt.Columns.Add("Số lượng yêu cầu", typeof(int));

                    foreach (var request in result.Data)
                    {
                        dt.Rows.Add(
                            request.RequestID,
                            request.SenderName,
                            request.BookTitle,
                            request.BookAuthor,
                            request.BookCategory ?? "N/A",  // Add category (may be null from API)
                            request.RequestType,
                            request.RequestDate,
                            request.Status,
                            request.RequestedQuantity ?? 1
                        );
                    }

                    grid.DataSource = dt;
                    _logger.Log($"[LoadPendingRequests] Loaded {result.Data.Count} pending requests");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadPendingRequests] Error loading pending requests", ex);
                MessageBox.Show($"Error loading pending requests:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load all currently borrowed books from API into DataGridView for Librarian
        /// </summary>
        public static async Task LoadAllBorrowingBooks(DataGridView grid)
        {
            try
            {
                grid.DataSource = null;
                var result = await _apiClient.GetMyRequestsAsync(status: 1); // Status 1 = Active/Borrowed

                if (!result.Success)
                {
                    MessageBox.Show($"Error loading borrowing books:\n{result.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (result.Data != null && result.Data.Count > 0)
                {
                    var dt = new System.Data.DataTable();
                    dt.Columns.Add("Mã yêu cầu", typeof(int));
                    dt.Columns.Add("Tên người gửi", typeof(string));
                    dt.Columns.Add("Tiêu đề", typeof(string));
                    dt.Columns.Add("Tác giả", typeof(string));
                    dt.Columns.Add("Ngày mượn", typeof(DateTime));
                    dt.Columns.Add("Ngày hết hạn", typeof(DateTime));
                    dt.Columns.Add("Trạng thái", typeof(string));
                    dt.Columns.Add("Ngày còn lại", typeof(int));

                    foreach (var request in result.Data)
                    {
                        dt.Rows.Add(
                            request.RequestID,
                            request.SenderName,
                            request.BookTitle,
                            request.BookAuthor,
                            request.RequestDate,
                            request.DueDate ?? DateTime.MinValue,
                            request.Status,
                            request.DaysRemaining ?? 0
                        );
                    }

                    grid.DataSource = dt;
                    _logger.Log($"[LoadAllBorrowingBooks] Loaded {result.Data.Count} borrowing books");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadAllBorrowingBooks] Error loading borrowing books", ex);
                MessageBox.Show($"Error loading borrowing books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load request history from API into DataGridView for Librarian
        /// </summary>
        public static async Task LoadRequestHistory(DataGridView grid)
        {
            try
            {
                grid.DataSource = null;
                // Load all requests with status 2 (completed/returned) and 3 (rejected)
                var resultCompleted = await _apiClient.GetMyRequestsAsync(status: 2);
                var resultRejected = await _apiClient.GetMyRequestsAsync(status: 3);

                var dt = new System.Data.DataTable();
                dt.Columns.Add("Mã yêu cầu", typeof(int));
                dt.Columns.Add("Tên người gửi", typeof(string));
                dt.Columns.Add("Tiêu đề", typeof(string));
                dt.Columns.Add("Loại yêu cầu", typeof(string));
                dt.Columns.Add("Ngày yêu cầu", typeof(DateTime));
                dt.Columns.Add("Ngày duyệt", typeof(DateTime));
                dt.Columns.Add("Trạng thái", typeof(string));

                if (resultCompleted.Success && resultCompleted.Data != null)
                {
                    foreach (var request in resultCompleted.Data)
                    {
                        dt.Rows.Add(
                            request.RequestID,
                            request.SenderName,
                            request.BookTitle,
                            request.RequestType,
                            request.RequestDate,
                            request.ApprovalDate ?? DateTime.MinValue,
                            request.Status
                        );
                    }
                }

                if (resultRejected.Success && resultRejected.Data != null)
                {
                    foreach (var request in resultRejected.Data)
                    {
                        dt.Rows.Add(
                            request.RequestID,
                            request.SenderName,
                            request.BookTitle,
                            request.RequestType,
                            request.RequestDate,
                            request.ApprovalDate ?? DateTime.MinValue,
                            request.Status
                        );
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    grid.DataSource = dt;
                    _logger.Log($"[LoadRequestHistory] Loaded {dt.Rows.Count} history records");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadRequestHistory] Error loading history", ex);
                MessageBox.Show($"Error loading history:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Apply combined filters using original DataTable as source (prevents filter compounding)
        /// Only shows rows that match ALL selected criteria
        /// Pass empty string or "All" to skip that criterion
        /// </summary>
        public static void ApplyCombinedFilterFromSource(DataGridView grid, System.Data.DataTable originalData, 
            Dictionary<string, string> filterCriteria)
        {
            try
            {
                if (originalData == null || originalData.Rows.Count == 0)
                {
                    grid.DataSource = originalData;
                    return;
                }

                // If no criteria or all empty, show all data from source
                var activeCriteria = filterCriteria
                    .Where(x => !string.IsNullOrEmpty(x.Value) && x.Value.ToLower() != "all")
                    .ToList();

                if (activeCriteria.Count == 0)
                {
                    grid.DataSource = originalData.Copy();
                    return;
                }

                // Build AND filter expression: all criteria must be true (using original data)
                var filtered = (IEnumerable<DataRow>)originalData.AsEnumerable();

                foreach (var criterion in activeCriteria)
                {
                    var fieldName = criterion.Key;
                    var selectedValue = criterion.Value;

                    // Check if column exists
                    if (!originalData.Columns.Contains(fieldName))
                    {
                        _logger.Log($"[ApplyCombinedFilterFromSource] Column '{fieldName}' not found in source DataTable");
                        continue;
                    }

                    filtered = filtered.Where(row =>
                        (row[fieldName]?.ToString() ?? "").Equals(selectedValue, StringComparison.OrdinalIgnoreCase)
                    );
                }

                if (filtered.Any())
                {
                    grid.DataSource = filtered.CopyToDataTable();
                    _logger.Log($"[ApplyCombinedFilterFromSource] Filtered to {filtered.Count()} rows");
                }
                else
                {
                    // No results found, show empty grid
                    grid.DataSource = originalData.Clone();
                    _logger.Log("[ApplyCombinedFilterFromSource] No rows matched the filter criteria");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[ApplyCombinedFilterFromSource] Error applying combined filter", ex);
            }
        }

        /// <summary>
        /// Apply combined filters to DataGridView with AND logic
        /// Only shows rows that match ALL selected criteria
        /// Pass "All" as value to skip that criterion
        /// WARNING: Uses grid.DataSource directly - can compound filters. Use ApplyCombinedFilterFromSource instead.
        /// </summary>
        public static void ApplyCombinedFilter(DataGridView grid, Dictionary<string, string> filterCriteria)
        {
            try
            {
                if (grid.DataSource is not System.Data.DataTable dt) return;

                // If no criteria or all empty, show all data
                var activeCriteria = filterCriteria
                    .Where(x => !string.IsNullOrEmpty(x.Value) && x.Value.ToLower() != "all")
                    .ToList();

                if (activeCriteria.Count == 0)
                {
                    grid.DataSource = dt;
                    return;
                }

                // Build AND filter expression: all criteria must be true
                var filtered = (IEnumerable<DataRow>)dt.AsEnumerable();

                foreach (var criterion in activeCriteria)
                {
                    var fieldName = criterion.Key;
                    var selectedValue = criterion.Value;

                    // Check if column exists
                    if (!dt.Columns.Contains(fieldName))
                    {
                        _logger.Log($"[ApplyCombinedFilter] Column '{fieldName}' not found in DataTable");
                        continue;
                    }

                    filtered = filtered.Where(row =>
                        (row[fieldName]?.ToString() ?? "").Equals(selectedValue, StringComparison.OrdinalIgnoreCase)
                    );
                }

                if (filtered.Any())
                {
                    grid.DataSource = filtered.CopyToDataTable();
                }
                else
                {
                    // No results found, show empty grid
                    grid.DataSource = dt.Clone();
                    _logger.Log("[ApplyCombinedFilter] No rows matched the filter criteria");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[ApplyCombinedFilter] Error applying combined filter", ex);
            }
        }

        /// <summary>
        /// Get unique values from a DataTable column (for populating ComboBoxes)
        /// </summary>
        public static List<string> GetUniqueValues(DataGridView grid, string columnName)
        {
            try
            {
                if (grid.DataSource is not System.Data.DataTable dt) return new List<string>();

                if (!dt.Columns.Contains(columnName))
                {
                    _logger.Log($"[GetUniqueValues] Column '{columnName}' not found");
                    return new List<string>();
                }

                var rows = dt.AsEnumerable();
                var uniqueValues = rows
                    .Select(row => row[columnName]?.ToString() ?? "")
                    .Where(val => !string.IsNullOrEmpty(val))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(val => val)
                    .ToList();

                return uniqueValues;
            }
            catch (Exception ex)
            {
                _logger.LogError("[GetUniqueValues] Error getting unique values", ex);
                return new List<string>();
            }
        }

        /// <summary>
        /// Populate ComboBox with unique values from DataGridView column + "All" option
        /// </summary>
        public static void PopulateComboBoxFromGrid(ComboBox comboBox, DataGridView grid, string columnName)
        {
            try
            {
                comboBox.Items.Clear();
                comboBox.Items.Add("All");

                var uniqueValues = GetUniqueValues(grid, columnName);
                foreach (var value in uniqueValues)
                {
                    comboBox.Items.Add(value);
                }

                comboBox.SelectedIndex = 0; // Select "All" by default
                _logger.Log($"[PopulateComboBoxFromGrid] Populated {comboBox.Name} with {uniqueValues.Count + 1} items");
            }
            catch (Exception ex)
            {
                _logger.LogError("[PopulateComboBoxFromGrid] Error populating ComboBox", ex);
            }
        }
    }
}
