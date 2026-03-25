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
        /// Populate request detail fields from selected DataGridView row (for pending requests)
        /// </summary>
        public static void PopulateRequestDetailFromGrid(DataGridView grid, TextBox txtRequestId, TextBox txtSenderName,
            TextBox txtBookTitle, TextBox txtAuthor, TextBox txtCategory, TextBox txtRequestType, TextBox txtRequestDate, TextBox txtQuantity)
        {
            try
            {
                if (grid.SelectedRows.Count == 0)
                {
                    ClearRequestDetailFields(txtRequestId, txtSenderName, txtBookTitle, txtAuthor, txtCategory, txtRequestType, txtRequestDate, txtQuantity);
                    return;
                }

                var row = grid.SelectedRows[0];
                txtRequestId.Text = row.Cells["Mã yêu cầu"]?.Value?.ToString() ?? "";
                txtSenderName.Text = row.Cells["Tên người gửi"]?.Value?.ToString() ?? "";
                txtBookTitle.Text = row.Cells["Tiêu đề"]?.Value?.ToString() ?? "";
                txtAuthor.Text = row.Cells["Tác giả"]?.Value?.ToString() ?? "";
                txtCategory.Text = row.Cells["Danh mục"]?.Value?.ToString() ?? "";
                txtRequestType.Text = row.Cells["Loại yêu cầu"]?.Value?.ToString() ?? "";
                txtRequestDate.Text = row.Cells["Ngày yêu cầu"]?.Value?.ToString() ?? "";
                txtQuantity.Text = row.Cells["Số lượng yêu cầu"]?.Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                _logger.LogError("[PopulateRequestDetailFromGrid] Error populating request details", ex);
            }
        }

        /// <summary>
        /// Clear all request detail text fields
        /// </summary>
        private static void ClearRequestDetailFields(TextBox txtRequestId, TextBox txtSenderName, TextBox txtBookTitle,
            TextBox txtAuthor, TextBox txtCategory, TextBox txtRequestType, TextBox txtRequestDate, TextBox txtQuantity)
        {
            txtRequestId.Clear();
            txtSenderName.Clear();
            txtBookTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtRequestType.Clear();
            txtRequestDate.Clear();
            txtQuantity.Clear();
        }

        /// <summary>
        /// Populate detail fields from selected DataGridView row
        /// </summary>
        public static void PopulateDetailFromGrid(DataGridView grid, TextBox txtBookId, TextBox txtTitle,
            TextBox txtAuthor, TextBox txtCategory, TextBox txtBorrowDate, TextBox? txtReturnDate, TextBox txtStatus)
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
                if (txtReturnDate != null)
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
            TextBox txtCategory, TextBox txtBorrowDate, TextBox? txtReturnDate, TextBox txtStatus)
        {
            txtBookId.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtBorrowDate.Clear();
            txtReturnDate?.Clear();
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

                // Always create DataTable with proper columns, even if no data
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Mã sách", typeof(int));
                dt.Columns.Add("Tiêu đề", typeof(string));
                dt.Columns.Add("Tác giả", typeof(string));
                dt.Columns.Add("Danh mục", typeof(string));
                dt.Columns.Add("Tổng số", typeof(int));
                dt.Columns.Add("Còn lại", typeof(int));

                if (result.Data != null && result.Data.Count > 0)
                {
                    foreach (var book in result.Data)
                    {
                        dt.Rows.Add(book.BookID, book.Title, book.Author, book.Category, book.TotalQuantity, book.AvailableQuantity);
                    }
                    _logger.Log($"[LoadAvailableBooks] Loaded {result.Data.Count} available books");
                }
                else
                {
                    _logger.Log("[LoadAvailableBooks] No available books found");
                }

                grid.DataSource = dt;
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

                // Always create DataTable with proper columns, even if no data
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

                if (result.Data != null && result.Data.Count > 0)
                {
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

                    _logger.Log($"[LoadBorrowedBooks] Loaded {result.Data.Count} borrowed books for user {userId}");
                }
                else
                {
                    _logger.Log($"[LoadBorrowedBooks] No borrowed books found for user {userId}");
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

                // Always create DataTable with proper columns, even if no data
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Mã sách", typeof(int));
                dt.Columns.Add("Tiêu đề", typeof(string));
                dt.Columns.Add("Tác giả", typeof(string));
                dt.Columns.Add("Danh mục", typeof(string));
                dt.Columns.Add("Tổng số", typeof(int));
                dt.Columns.Add("Còn lại", typeof(int));

                if (result.Data != null && result.Data.Count > 0)
                {
                    foreach (var book in result.Data)
                    {
                        dt.Rows.Add(book.BookID, book.Title, book.Author, book.Category, book.TotalQuantity, book.AvailableQuantity);
                    }
                    _logger.Log($"[LoadAllBooks] Loaded {result.Data.Count} books");
                }
                else
                {
                    _logger.Log("[LoadAllBooks] No books found");
                }

                grid.DataSource = dt;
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

                // Always create DataTable with proper columns, even if no data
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

                if (result.Data != null && result.Data.Count > 0)
                {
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
                    _logger.Log($"[LoadPendingRequests] Loaded {result.Data.Count} pending requests");
                }
                else
                {
                    _logger.Log("[LoadPendingRequests] No pending requests found");
                }

                grid.DataSource = dt;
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

                // Always create DataTable with proper columns, even if no data
                var dt = new System.Data.DataTable();
                dt.Columns.Add("Mã yêu cầu", typeof(int));
                dt.Columns.Add("Tên người gửi", typeof(string));
                dt.Columns.Add("Tiêu đề", typeof(string));
                dt.Columns.Add("Tác giả", typeof(string));
                dt.Columns.Add("Ngày mượn", typeof(DateTime));
                dt.Columns.Add("Ngày hết hạn", typeof(DateTime));
                dt.Columns.Add("Trạng thái", typeof(string));
                dt.Columns.Add("Ngày còn lại", typeof(int));

                if (result.Data != null && result.Data.Count > 0)
                {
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
                    _logger.Log($"[LoadAllBorrowingBooks] Loaded {result.Data.Count} borrowing books");
                }
                else
                {
                    _logger.Log("[LoadAllBorrowingBooks] No borrowing books found");
                }

                grid.DataSource = dt;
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

                grid.DataSource = dt;
                
                if (dt.Rows.Count > 0)
                {
                    _logger.Log($"[LoadRequestHistory] Loaded {dt.Rows.Count} history records");
                }
                else
                {
                    _logger.Log("[LoadRequestHistory] No history records found");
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

        /// <summary>
        /// Show a dialog to input borrow quantity without using FormBorrowInput
        /// </summary>
        public static bool ShowQuantityDialog(string bookTitle, out int quantity)
        {
            quantity = 1;

            using var form = new Form
            {
                Text = "Nhập số lượng mượn",
                Size = new System.Drawing.Size(400, 180),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblBook = new Label
            {
                Text = $"Sách: {bookTitle}",
                Left = 15,
                Top = 15,
                Width = 350,
                Height = 20,
                AutoSize = false
            };

            var lblQuantity = new Label
            {
                Text = "Số lượng:",
                Left = 15,
                Top = 50,
                AutoSize = true
            };

            var numQuantity = new NumericUpDown
            {
                Value = 1,
                Minimum = 1,
                Maximum = 100,
                Left = 100,
                Top = 48,
                Width = 100
            };

            var btnOk = new Button
            {
                Text = "OK",
                Left = 150,
                Top = 100,
                Width = 75,
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Left = 235,
                Top = 100,
                Width = 75,
                DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[] { lblBook, lblQuantity, numQuantity, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (form.ShowDialog() == DialogResult.OK)
            {
                quantity = (int)numQuantity.Value;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Show a dialog to input borrow details: borrow date, return date, and quantity
        /// Returns today's date for borrow date, allows setting return date with constraints
        /// </summary>
        public static bool ShowBorrowDialog(string bookTitle, out DateTime borrowDate, out DateTime returnDate, out int quantity)
        {
            borrowDate = DateTime.Now;
            returnDate = DateTime.Now.AddDays(1);
            quantity = 1;

            using var form = new Form
            {
                Text = "Chi tiết mượn sách",
                Size = new System.Drawing.Size(450, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblBook = new Label
            {
                Text = $"Sách: {bookTitle}",
                Left = 15,
                Top = 15,
                Width = 400,
                Height = 20,
                AutoSize = false
            };

            var lblBorrowDate = new Label
            {
                Text = "Ngày mượn:",
                Left = 15,
                Top = 50,
                AutoSize = true
            };

            var dtpBorrowDate = new DateTimePicker
            {
                Value = DateTime.Now,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Left = 150,
                Top = 48,
                Width = 250,
                Enabled = false  // Make read-only - users cannot change borrow date
            };

            var lblReturnDate = new Label
            {
                Text = "Ngày trả:",
                Left = 15,
                Top = 90,
                AutoSize = true
            };

            var dtpReturnDate = new DateTimePicker
            {
                Value = DateTime.Now.AddDays(1),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Left = 150,
                Top = 88,
                Width = 250,
                MinDate = DateTime.Now.AddDays(1),
                MaxDate = DateTime.Now.AddDays(7)
            };

            var lblQuantity = new Label
            {
                Text = "Số lượng:",
                Left = 15,
                Top = 130,
                AutoSize = true
            };

            var numQuantity = new NumericUpDown
            {
                Value = 1,
                Minimum = 1,
                Maximum = 100,
                Left = 150,
                Top = 128,
                Width = 100
            };

            var btnOk = new Button
            {
                Text = "OK",
                Left = 200,
                Top = 180,
                Width = 75,
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Left = 285,
                Top = 180,
                Width = 75,
                DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[] { lblBook, lblBorrowDate, dtpBorrowDate, lblReturnDate, dtpReturnDate, lblQuantity, numQuantity, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (form.ShowDialog() == DialogResult.OK)
            {
                borrowDate = dtpBorrowDate.Value;
                returnDate = dtpReturnDate.Value;
                quantity = (int)numQuantity.Value;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Check pending requests against available quantity and highlight unavailable books in red
        /// Updates status column to "Không khả dụng" if requested quantity > available quantity
        /// </summary>
        public static void CheckAndHighlightUnavailableBooks(DataGridView dgvPendingRequests, DataGridView dgvBooks)
        {
            try
            {
                if (dgvPendingRequests.DataSource is not System.Data.DataTable dtRequests) return;
                if (dgvBooks.DataSource is not System.Data.DataTable dtBooks) return;

                foreach (DataGridViewRow row in dgvPendingRequests.Rows)
                {
                    if (row.Index < 0 || row.Index >= dtRequests.Rows.Count) continue;

                    var dataRow = dtRequests.Rows[row.Index];
                    
                    // Get requested quantity and book ID
                    int requestedQty = 0;
                    int bookId = 0;
                    
                    if (int.TryParse(dataRow["Số lượng yêu cầu"]?.ToString() ?? "0", out int qty))
                        requestedQty = qty;
                    
                    // Try to get book ID from the DataTable
                    if (dataRow.Table.Columns.Contains("Mã sách") && int.TryParse(dataRow["Mã sách"]?.ToString() ?? "0", out int bId))
                        bookId = bId;
                    
                    if (bookId == 0 || requestedQty == 0) continue;

                    // Find corresponding book in books grid to get available quantity
                    int availableQty = 0;
                    foreach (DataRow bookRow in dtBooks.Rows)
                    {
                        if (int.TryParse(bookRow["Mã sách"]?.ToString() ?? "0", out int bid) && bid == bookId)
                        {
                            if (int.TryParse(bookRow["Còn lại"]?.ToString() ?? "0", out int av))
                            {
                                availableQty = av;
                            }
                            break;
                        }
                    }

                    // If requested > available, mark as unavailable
                    if (requestedQty > availableQty)
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
                        row.DefaultCellStyle.Font = new System.Drawing.Font(row.DefaultCellStyle.Font ?? new System.Drawing.Font("Arial", 10), System.Drawing.FontStyle.Bold);
                        
                        // Update status column if it exists
                        if (dgvPendingRequests.Columns.Contains("Trạng thái"))
                        {
                            row.Cells["Trạng thái"].Value = "Không khả dụng";
                        }
                        else if (dgvPendingRequests.Columns.Contains("Status"))
                        {
                            row.Cells["Status"].Value = "Không khả dụng";
                        }
                        
                        _logger.Log($"[CheckAndHighlightUnavailableBooks] Book ID {bookId} marked unavailable - Requested: {requestedQty}, Available: {availableQty}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[CheckAndHighlightUnavailableBooks] Error checking availability", ex);
            }
        }

        /// <summary>
        /// Asynchronously populate book details by fetching from API (ensures proper alignment)
        /// </summary>
        public static async Task PopulateBookDetailFromApiAsync(int bookId, TextBox txtBookId, TextBox txtTitle,
            TextBox txtAuthor, TextBox txtCategory, TextBox? txtBorrowDate = null, TextBox? txtReturnDate = null, TextBox? txtStatus = null)
        {
            try
            {
                var result = await _apiClient.GetBooksAsync(onlyAvailable: false);
                
                if (!result.Success || result.Data == null)
                {
                    MessageBox.Show($"Lỗi tải thông tin sách:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Find the book by ID
                var book = result.Data.FirstOrDefault(b => b.BookID == bookId);
                if (book == null)
                {
                    MessageBox.Show($"Không tìm thấy sách với ID {bookId}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Populate detail fields with fresh API data
                txtBookId.Text = book.BookID.ToString();
                txtTitle.Text = book.Title ?? "";
                txtAuthor.Text = book.Author ?? "";
                txtCategory.Text = book.Category ?? "";
                
                _logger.Log($"[PopulateBookDetailFromApiAsync] Populated details for book {bookId}");
            }
            catch (Exception ex)
            {
                _logger.LogError("[PopulateBookDetailFromApiAsync] Error populating book details", ex);
            }
        }

        /// <summary>
        /// Asynchronously populate request details by fetching from API (ensures proper alignment)
        /// Includes fetching the sender's role from user data
        /// </summary>
        public static async Task PopulateRequestDetailFromApiAsync(int requestId, TextBox txtRequestId, TextBox txtSenderName,
            TextBox txtBookTitle, TextBox txtAuthor, TextBox txtCategory, TextBox txtRequestType, TextBox txtRequestDate, TextBox txtQuantity, TextBox txtSenderRole = null)
        {
            try
            {
                var result = await _apiClient.GetPendingRequestsAsync();

                if (!result.Success || result.Data == null)
                {
                    MessageBox.Show($"Lỗi tải thông tin yêu cầu:\n{result.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Find the request by ID
                var request = result.Data.FirstOrDefault(r => r.RequestID == requestId);
                if (request == null)
                {
                    MessageBox.Show($"Không tìm thấy yêu cầu với ID {requestId}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Populate detail fields with fresh API data (properly aligned)
                txtRequestId.Text = request.RequestID.ToString();
                txtSenderName.Text = request.SenderName ?? "";
                txtBookTitle.Text = request.BookTitle ?? "";
                txtAuthor.Text = request.BookAuthor ?? "";
                txtCategory.Text = request.BookCategory ?? "";
                txtRequestType.Text = request.RequestType ?? "";
                txtRequestDate.Text = request.RequestDate.ToString("dd/MM/yyyy") ?? "";
                txtQuantity.Text = (request.RequestedQuantity ?? 1).ToString();

                // Fetch sender's role if txtSenderRole is provided
                if (txtSenderRole != null && request.SenderID > 0)
                {
                    try
                    {
                        var userResult = await _apiClient.GetUserByIdAsync(request.SenderID);
                        if (userResult.Success && userResult.Data != null)
                        {
                            txtSenderRole.Text = userResult.Data.RoleName ?? "";
                        }
                        else
                        {
                            txtSenderRole.Text = "";
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("[PopulateRequestDetailFromApiAsync] Error fetching sender role", ex);
                        txtSenderRole.Text = "";
                    }
                }

                _logger.Log($"[PopulateRequestDetailFromApiAsync] Populated details for request {requestId}");
            }
            catch (Exception ex)
            {
                _logger.LogError("[PopulateRequestDetailFromApiAsync] Error populating request details", ex);
            }
        }
    }
}

