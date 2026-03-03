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
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _username;
        private int _userId;

        public Student(string username)
        {
            InitializeComponent();
            _username = username;

            // Wire up events to new Designer controls
            btnBorrow.Click += BtnMuon_Click;
            btnReturn.Click += BtnTra_Click;
            logouttsmi.Click += logOutToolStripMenuItem_Click;

            // Configure DataGridView selection modes
            dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Wire up selection changed events to populate detail textboxes
            dgvAvailable.SelectionChanged += DgvAvailable_SelectionChanged;
            dgvBorrowed.SelectionChanged += DgvBorrowed_SelectionChanged;

            // Color-code borrowed books by overdue status
            dgvBorrowed.CellFormatting += DgvBorrowed_CellFormatting;
        }

        // ════════════════════════════════════════════════════════════
        //  CELL FORMATTING — highlight overdue / near-due rows
        // ════════════════════════════════════════════════════════════
        private void DgvBorrowed_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBorrowed.Rows[e.RowIndex];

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
        //  SELECTION CHANGED — populate detail textboxes
        // ════════════════════════════════════════════════════════════
        private void DgvAvailable_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvAvailable);
        }

        private void DgvBorrowed_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvBorrowed);
        }

        private void PopulateDetailFromGrid(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                ClearDetailTextBoxes();
                return;
            }

            var row = dgv.SelectedRows[0];
            textBox1.Text = GetCellText(row, "BookID", "Mã sách");
            textBox2.Text = GetCellText(row, "Title", "Tên sách");
            textBox3.Text = GetCellText(row, "Author", "Tác giả");
            textBox4.Text = GetCellText(row, "Category", "Loại sách", "Thể loại");
            textBox5.Text = GetCellText(row, "BorrowDate", "Ngày mượn");
            textBox6.Text = GetCellText(row, "ReturnDate", "Ngày trả", "DueDate");
            textBox7.Text = GetCellText(row, "Status", "Trạng thái");
        }

        private static string GetCellText(DataGridViewRow row, params string[] possibleColumnNames)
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

        private void ClearDetailTextBoxes()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
        }

        // ════════════════════════════════════════════════════════════
        //  FORM LOAD — wired via Designer as Student_Load_1
        // ════════════════════════════════════════════════════════════
        private void Student_Load_1(object sender, EventArgs e)
        {
            try
            {
                _userId = GetUserIdByUsername(_username);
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

                LoadAvailableBooks();
                LoadBorrowedBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT MƯỢN SÁCH (btnBorrow)
        // ════════════════════════════════════════════════════════════
        private void BtnMuon_Click(object? sender, EventArgs e)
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
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "Muon";
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = quantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadAvailableBooks();
                LoadBorrowedBooks();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT TRẢ SÁCH (btnReturn) — select from dgvBorrowed
        // ════════════════════════════════════════════════════════════
        private void BtnTra_Click(object? sender, EventArgs e)
        {
            if (dgvBorrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBorrowed.SelectedRows[0];

            int bookId = 0;
            int quantity = 1;
            int requestId = 0;

            if (dgvBorrowed.Columns.Contains("BookID"))
                bookId = Convert.ToInt32(row.Cells["BookID"].Value);
            if (dgvBorrowed.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dgvBorrowed.Columns.Contains("Số lượng YC"))
                quantity = Convert.ToInt32(row.Cells["Số lượng YC"].Value);
            else if (dgvBorrowed.Columns.Contains("Quantity"))
                quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

            // If BookID not directly available, fetch from RequestID
            if (bookId == 0 && requestId > 0)
            {
                try
                {
                    using var connFetch = new SqlConnection(ConnectionString);
                    connFetch.Open();
                    using var cmdGetBook = new SqlCommand("SELECT BookID FROM Requests WHERE RequestID = @RequestID", connFetch);
                    cmdGetBook.Parameters.AddWithValue("@RequestID", requestId);
                    var result = cmdGetBook.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        bookId = Convert.ToInt32(result);
                }
                catch { }
            }

            if (bookId == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin sách cho mục này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "Tra";
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = quantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadAvailableBooks();
                LoadBorrowedBooks();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu trả:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  DATA LOADING — populate the two DataGridViews
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Loads available books into dgvAvailable (tab "Sách có sẵn").
        /// </summary>
        private void LoadAvailableBooks()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_GetBooks", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OnlyAvailable", SqlDbType.Bit).Value = 1;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvAvailable.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvAvailable.Columns)
                    col.Visible = false;

                if (dgvAvailable.Columns.Contains("Title"))
                {
                    dgvAvailable.Columns["Title"]!.Visible = true;
                    dgvAvailable.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvAvailable.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvAvailable.Columns.Contains("AvailableQuantity"))
                {
                    dgvAvailable.Columns["AvailableQuantity"]!.Visible = true;
                    dgvAvailable.Columns["AvailableQuantity"]!.HeaderText = "Số lượng còn";
                    dgvAvailable.Columns["AvailableQuantity"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads books currently borrowed by this user into dgvBorrowed (tab "Sách đã mượn").
        /// </summary>
        private void LoadBorrowedBooks()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_GetBorrowedBooks", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = _userId;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvBorrowed.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvBorrowed.Columns)
                    col.Visible = false;

                if (dgvBorrowed.Columns.Contains("Title"))
                {
                    dgvBorrowed.Columns["Title"]!.Visible = true;
                    dgvBorrowed.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvBorrowed.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dgvBorrowed.Columns.Contains("DaysRemaining"))
                    dgvBorrowed.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dgvBorrowed.Columns.Contains("OverdueDays"))
                    dgvBorrowed.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải sách đang mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HÀM HỖ TRỢ
        // ════════════════════════════════════════════════════════════

        private int GetUserIdByUsername(string username)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand("sp_GetUserIdByUsername", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? (int)result : 0;
        }

        // ════════════════════════════════════════════════════════════
        //  ĐĂNG XUẤT
        // ════════════════════════════════════════════════════════════
        private void logOutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Hide();
                var loginForm = new LoginScreen();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();
            }
        }
    }
}
