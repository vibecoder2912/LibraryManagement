using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.Main_Forms
{
    public partial class Librarian : Form
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _username;
        private int _userId;

        public Librarian(string username)
        {
            InitializeComponent();
            _username = username;

            // Wire up events to new Designer controls
            this.Load += Librarian_Load;
            btnApprove.Click += BtnDuyet_Click;
            btnReject.Click += BtnTuChoi_Click;
            btnAddBook.Click += BtnAddBook_Click;
            btnUpdateBook.Click += BtnUpdateBook_Click;
            logouttsmi.Click += LogOutToolStripMenuItem_Click;

            // Configure DataGridView selection modes
            dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Wire up selection changed events to populate detail textboxes
            dgvPending.SelectionChanged += DgvPending_SelectionChanged;
            dgvBooks.SelectionChanged += DgvBooks_SelectionChanged;
            dgvBorrowing.SelectionChanged += DgvBorrowing_SelectionChanged;
            dgvHistory.SelectionChanged += DgvHistory_SelectionChanged;
        }

        // ════════════════════════════════════════════════════════════
        //  SELECTION CHANGED — populate detail textboxes
        // ════════════════════════════════════════════════════════════
        private void DgvPending_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvPending);
        }

        private void DgvBooks_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvBooks);
        }

        private void DgvBorrowing_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvBorrowing);
        }

        private void DgvHistory_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateDetailFromGrid(dgvHistory);
        }

        private void PopulateDetailFromGrid(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                ClearDetailTextBoxes();
                return;
            }

            var row = dgv.SelectedRows[0];
            textBox1.Text = GetCellText(row, "BookID", "Mã sách", "RequestID");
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
        //  FORM LOAD
        // ════════════════════════════════════════════════════════════
        private void Librarian_Load(object? sender, EventArgs e)
        {
            try
            {
                _userId = GetUserIdByUsername(_username);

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
        private void BtnDuyet_Click(object? sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần duyệt từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvPending.SelectedRows[0];
            int requestId = 0;
            string requestType = "";

            if (dgvPending.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dgvPending.Columns.Contains("Loại yêu cầu"))
                requestType = row.Cells["Loại yêu cầu"].Value?.ToString() ?? "";
            else if (dgvPending.Columns.Contains("RequestType"))
                requestType = row.Cells["RequestType"].Value?.ToString() ?? "";

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                if (requestType == "ThemSachMoi" || requestType == "TaiBan")
                {
                    ApproveGenericRequest(conn, requestId);
                }
                else
                {
                    // Approve Muon/Tra/GiaHan requests
                    using var cmd = new SqlCommand("sp_ApproveRequest", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                    cmd.Parameters.Add("@ApproverID", SqlDbType.Int).Value = _userId;

                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string msg = reader["Message"]?.ToString() ?? "Thành công";
                        MessageBox.Show(msg, "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadPendingRequests();
                LoadBooks();
                LoadBorrowingBooks();
                LoadHistory();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi duyệt yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT TỪ CHỐI (btnReject)
        // ════════════════════════════════════════════════════════════
        private void BtnTuChoi_Click(object? sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần từ chối từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvPending.SelectedRows[0];
            int requestId = 0;

            if (dgvPending.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);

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
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_RejectRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                cmd.Parameters.Add("@ApproverID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Đã từ chối";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadPendingRequests();
                LoadHistory();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi từ chối yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT THÊM SÁCH (btnAddBook)
        // ════════════════════════════════════════════════════════════
        private void BtnAddBook_Click(object? sender, EventArgs e)
        {
            using var popup = new FormBookInput();
            popup.Text = "Thêm sách mới";

            if (popup.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "INSERT INTO Books (Title, Author, Category, TotalQuantity, AvailableQuantity) " +
                    "VALUES (@Title, @Author, @Category, @TotalQuantity, @TotalQuantity)", conn);
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = popup.BookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = popup.Author;
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@TotalQuantity", SqlDbType.Int).Value = popup.TotalQuantity;

                cmd.ExecuteNonQuery();

                MessageBox.Show("Đã thêm sách thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadBooks();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi thêm sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT CẬP NHẬT SÁCH (btnUpdateBook)
        // ════════════════════════════════════════════════════════════
        private void BtnUpdateBook_Click(object? sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần cập nhật từ tab 'Sách trong thư viện'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBooks.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["BookID"].Value);

            // Pre-fill the form with current values from detail textboxes
            using var popup = new FormBookInput();
            popup.Text = "Cập nhật sách";

            if (popup.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE Books SET Title = @Title, Author = @Author, Category = @Category, " +
                    "TotalQuantity = @TotalQuantity WHERE BookID = @BookID", conn);
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = popup.BookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = popup.Author;
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@TotalQuantity", SqlDbType.Int).Value = popup.TotalQuantity;

                int affected = cmd.ExecuteNonQuery();

                if (affected > 0)
                    MessageBox.Show("Đã cập nhật sách thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không tìm thấy sách để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadBooks();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cập nhật sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  DATA LOADING — populate the four DataGridViews
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Loads pending requests into dgvPending (tab "Yêu cầu chờ duyệt").
        /// </summary>
        private void LoadPendingRequests()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewAllRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 0; // Pending

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvPending.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvPending.Columns)
                    col.Visible = false;

                if (dgvPending.Columns.Contains("RequestID"))
                {
                    dgvPending.Columns["RequestID"]!.Visible = true;
                    dgvPending.Columns["RequestID"]!.HeaderText = "Mã yêu cầu";
                    dgvPending.Columns["RequestID"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvPending.Columns.Contains("Title"))
                {
                    dgvPending.Columns["Title"]!.Visible = true;
                    dgvPending.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvPending.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải yêu cầu chờ duyệt:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads all books into dgvBooks (tab "Sách trong thư viện").
        /// </summary>
        private void LoadBooks()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_GetBooks", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OnlyAvailable", SqlDbType.Bit).Value = 0;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvBooks.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvBooks.Columns)
                    col.Visible = false;

                if (dgvBooks.Columns.Contains("BookID"))
                {
                    dgvBooks.Columns["BookID"]!.Visible = true;
                    dgvBooks.Columns["BookID"]!.HeaderText = "Mã sách";
                    dgvBooks.Columns["BookID"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvBooks.Columns.Contains("Title"))
                {
                    dgvBooks.Columns["Title"]!.Visible = true;
                    dgvBooks.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvBooks.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads currently borrowed books into dgvBorrowing (tab "Sách đang được mượn").
        /// </summary>
        private void LoadBorrowingBooks()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewAllRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 1; // Approved / currently borrowed

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvBorrowing.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvBorrowing.Columns)
                    col.Visible = false;

                if (dgvBorrowing.Columns.Contains("Title"))
                {
                    dgvBorrowing.Columns["Title"]!.Visible = true;
                    dgvBorrowing.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvBorrowing.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dgvBorrowing.Columns.Contains("DaysRemaining"))
                    dgvBorrowing.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dgvBorrowing.Columns.Contains("OverdueDays"))
                    dgvBorrowing.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải sách đang được mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads transaction history into dgvHistory (tab "Lịch sử giao dịch").
        /// </summary>
        private void LoadHistory()
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewAllRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value; // All

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvHistory.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvHistory.Columns)
                    col.Visible = false;

                if (dgvHistory.Columns.Contains("Title"))
                {
                    dgvHistory.Columns["Title"]!.Visible = true;
                    dgvHistory.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvHistory.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dgvHistory.Columns.Contains("DaysRemaining"))
                    dgvHistory.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dgvHistory.Columns.Contains("OverdueDays"))
                    dgvHistory.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HÀM HỖ TRỢ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Duyệt yêu cầu ThemSachMoi hoặc TaiBan thông qua sp_ApproveGenericRequest.
        /// </summary>
        private void ApproveGenericRequest(SqlConnection conn, int requestId)
        {
            using var cmd = new SqlCommand("sp_ApproveGenericRequest", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
            cmd.Parameters.Add("@ApproverID", SqlDbType.Int).Value = _userId;

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string msg = reader["Message"]?.ToString() ?? "Thành công";
                MessageBox.Show(msg, "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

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

        /// <summary>
        /// Hiển thị hộp thoại nhập liệu đơn giản và trả về văn bản đã nhập, hoặc null nếu bị hủy.
        /// </summary>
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

        // ════════════════════════════════════════════════════════════
        //  ĐĂNG XUẤT
        // ════════════════════════════════════════════════════════════
        private void LogOutToolStripMenuItem_Click(object? sender, EventArgs e)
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
