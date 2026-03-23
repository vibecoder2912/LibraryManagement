using System;
using System.Collections.Generic;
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
        /// Handle user logout - clear authentication and close form
        /// </summary>
        public static void Logout(Form form)
        {
            try
            {
                var confirm = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                _logger.Log("[LOGOUT] User logging out");
                AppConfig.ClearAuthentication();
                form.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError("[LOGOUT] Error during logout", ex);
                MessageBox.Show($"Logout error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                txtBookId.Text = row.Cells["BookID"]?.Value?.ToString() ?? "";
                txtTitle.Text = row.Cells["Title"]?.Value?.ToString() ?? "";
                txtAuthor.Text = row.Cells["Author"]?.Value?.ToString() ?? "";
                txtCategory.Text = row.Cells["Category"]?.Value?.ToString() ?? "";
                txtBorrowDate.Text = row.Cells["BorrowDate"]?.Value?.ToString() ?? "";
                txtReturnDate.Text = row.Cells["ReturnDate"]?.Value?.ToString() ?? "";
                txtStatus.Text = row.Cells["Status"]?.Value?.ToString() ?? "";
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
                var returnDateCell = row.Cells["ReturnDate"];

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
        public static async void LoadAvailableBooks(DataGridView grid)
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

                if (result.Data != null)
                {
                    var dt = new System.Data.DataTable();
                    // Populate DataTable from API response
                    // This would be populated based on BookDto structure
                    grid.DataSource = dt;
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
        public static async void LoadBorrowedBooks(DataGridView grid, int userId)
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

                if (result.Data != null)
                {
                    var dt = new System.Data.DataTable();
                    // Populate DataTable from API response
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[LoadBorrowedBooks] Error loading borrowed books", ex);
                MessageBox.Show($"Error loading borrowed books:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
