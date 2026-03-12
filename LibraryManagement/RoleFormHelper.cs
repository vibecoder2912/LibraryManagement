using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagement;

/// <summary>
/// Shared logic extracted from Student.cs and Lecturer.cs to eliminate ~90% duplication.
/// These forms have identical implementations for book loading, detail population,
/// cell formatting, and logout.
/// </summary>
public static class RoleFormHelper
{
    // ════════════════════════════════════════════════════════════
    //  DETAIL TEXTBOX POPULATION
    // ════════════════════════════════════════════════════════════

    public static void PopulateDetailFromGrid(
        DataGridView dgv,
        TextBox txtId, TextBox txtTitle, TextBox txtAuthor,
        TextBox txtCategory, TextBox txtBorrowDate, TextBox txtReturnDate, TextBox txtStatus)
    {
        if (dgv.SelectedRows.Count == 0)
        {
            ClearDetailTextBoxes(txtId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            return;
        }

        var row = dgv.SelectedRows[0];
        txtId.Text = GetCellText(row, "BookID", "Mã sách", "RequestID");
        txtTitle.Text = GetCellText(row, "Title", "Tên sách");
        txtAuthor.Text = GetCellText(row, "Author", "Tác giả");
        txtCategory.Text = GetCellText(row, "Category", "Loại sách", "Thể loại");
        txtBorrowDate.Text = GetCellText(row, "BorrowDate", "Ngày mượn", "DueDate");
        txtReturnDate.Text = GetCellText(row, "ReturnDate", "Ngày trả");
        txtStatus.Text = GetCellText(row, "Status", "Trạng thái");
    }

    public static string GetCellText(DataGridViewRow row, params string[] possibleColumnNames)
    {
        foreach (var name in possibleColumnNames)
        {
            if (row.DataGridView!.Columns.Contains(name))
            {
                var val = row.Cells[name].Value;
                if (val != null && val != DBNull.Value)
                    return val.ToString() ?? "";
            }
        }
        return "";
    }

    public static void ClearDetailTextBoxes(params TextBox[] boxes)
    {
        foreach (var tb in boxes)
            tb.Text = "";
    }

    // ════════════════════════════════════════════════════════════
    //  CELL FORMATTING — highlight overdue / near-due rows
    // ════════════════════════════════════════════════════════════

    public static void FormatBorrowedRow(DataGridView dgv, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgv.Rows[e.RowIndex];

        if (row.Cells.Cast<DataGridViewCell>().Any(c => c.OwningColumn.Name == "OverdueDays"))
        {
            var overdueDaysCell = row.Cells["OverdueDays"].Value;
            if (overdueDaysCell != DBNull.Value && overdueDaysCell != null)
            {
                int overdueDays = Convert.ToInt32(overdueDaysCell);
                if (overdueDays > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    return;
                }
            }
        }

        if (row.Cells.Cast<DataGridViewCell>().Any(c => c.OwningColumn.Name == "DaysRemaining"))
        {
            var daysRemainingCell = row.Cells["DaysRemaining"].Value;
            if (daysRemainingCell != DBNull.Value && daysRemainingCell != null)
            {
                int daysRemaining = Convert.ToInt32(daysRemainingCell);
                if (daysRemaining <= 1)
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }
    }

    // ════════════════════════════════════════════════════════════
    //  SEARCH / FILTER
    // ════════════════════════════════════════════════════════════

    /// <summary>
    /// Creates a search bar (TextBox + Button) at the top of the given TabPage,
    /// wired to filter the DataGridView by Title/Author/Category columns.
    /// </summary>
    public static TextBox AddSearchBar(TabPage tabPage, DataGridView dgv)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 32 };

        var txtSearch = new TextBox
        {
            PlaceholderText = "Tìm kiếm theo tên, tác giả, thể loại...",
            Dock = DockStyle.Fill
        };

        var btnClear = new Button
        {
            Text = "✕",
            Dock = DockStyle.Right,
            Width = 32,
            FlatStyle = FlatStyle.Flat
        };

        btnClear.Click += (s, e) => { txtSearch.Text = ""; };

        txtSearch.TextChanged += (s, e) =>
        {
            if (dgv.DataSource is DataTable dt)
            {
                string search = txtSearch.Text.Trim().Replace("'", "''");
                if (string.IsNullOrEmpty(search))
                {
                    dt.DefaultView.RowFilter = "";
                }
                else
                {
                    var filters = new List<string>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.DataType == typeof(string))
                            filters.Add($"[{col.ColumnName}] LIKE '%{search}%'");
                    }
                    dt.DefaultView.RowFilter = filters.Count > 0
                        ? string.Join(" OR ", filters)
                        : "";
                }
            }
        };

        panel.Controls.Add(txtSearch);
        panel.Controls.Add(btnClear);
        tabPage.Controls.Add(panel);
        panel.BringToFront();

        return txtSearch;
    }

    // ════════════════════════════════════════════════════════════
    //  DATA LOADING
    // ════════════════════════════════════════════════════════════

    public static void LoadAvailableBooks(DataGridView dgv)
    {
        var dt = Data.DatabaseHelper.ExecuteStoredProcedure("sp_GetBooks",
            Data.DatabaseHelper.Param("@OnlyAvailable", SqlDbType.Bit, 1));

        dgv.DataSource = dt;

        foreach (DataGridViewColumn col in dgv.Columns)
            col.Visible = false;

        if (dgv.Columns.Contains("Title"))
        {
            dgv.Columns["Title"]!.Visible = true;
            dgv.Columns["Title"]!.HeaderText = "Tên sách";
            dgv.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        if (dgv.Columns.Contains("AvailableQuantity"))
        {
            dgv.Columns["AvailableQuantity"]!.Visible = true;
            dgv.Columns["AvailableQuantity"]!.HeaderText = "Số lượng còn";
            dgv.Columns["AvailableQuantity"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }
    }

    public static void LoadBorrowedBooks(DataGridView dgv, int userId)
    {
        var dt = Data.DatabaseHelper.ExecuteStoredProcedure("sp_GetBorrowedBooks",
            Data.DatabaseHelper.Param("@UserID", SqlDbType.Int, userId));

        dgv.DataSource = dt;

        foreach (DataGridViewColumn col in dgv.Columns)
            col.Visible = false;

        if (dgv.Columns.Contains("Title"))
        {
            dgv.Columns["Title"]!.Visible = true;
            dgv.Columns["Title"]!.HeaderText = "Tên sách";
            dgv.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        if (dgv.Columns.Contains("DaysRemaining"))
            dgv.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
        if (dgv.Columns.Contains("OverdueDays"))
            dgv.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
    }

    // ════════════════════════════════════════════════════════════
    //  LOGOUT
    // ════════════════════════════════════════════════════════════

    public static void Logout(Form currentForm)
    {
        DialogResult confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            currentForm.Hide();
            var loginForm = new LoginScreen();
            loginForm.FormClosed += (s, args) => currentForm.Close();
            loginForm.Show();
        }
    }
}
