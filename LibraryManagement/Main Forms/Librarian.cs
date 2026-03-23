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
        private readonly string _username;
        private int _userId;

        public Librarian(string username)
        {
            InitializeComponent();
            _username = username;

            this.Load += Librarian_Load;
            btnApprove.Click += BtnDuyet_Click;
            btnReject.Click += BtnTuChoi_Click;
            btnAddBook.Click += BtnAddBook_Click;
            btnUpdateBook.Click += BtnUpdateBook_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dgvyccd.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvyccd.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvyccd, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dgvBooks.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvBooks, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dgvBorrowing.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvBorrowing, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);
            dgvHistory.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvHistory, txtrole, txtbookid, txtbookname, txtAuthor, txtCategory, txtRequestDate, txtSoluong);

            RoleFormHelper.AddSearchBar(tabPage1, dgvyccd);
            RoleFormHelper.AddSearchBar(tabPage2, dgvBooks);
            RoleFormHelper.AddSearchBar(tabPage3, dgvBorrowing);
            RoleFormHelper.AddSearchBar(tabPage4, dgvHistory);
        }

        private void Librarian_Load(object? sender, EventArgs e)
        {
            try
            {
                _userId = Data.DatabaseHelper.GetUserIdByUsername(_username);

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
            if (dgvyccd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần duyệt từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvyccd.SelectedRows[0];
            int requestId = 0;
            string requestType = "";

            if (dgvyccd.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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
            if (dgvyccd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần từ chối từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvyccd.SelectedRows[0];
            int requestId = 0;

            if (dgvyccd.Columns.Contains("RequestID"))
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_RejectRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                cmd.Parameters.Add("@ApproverID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@RejectReason", SqlDbType.NVarChar, 500).Value =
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                // Read current quantities to adjust AvailableQuantity proportionally
                int oldTotal = 0, oldAvailable = 0;
                using (var cmdRead = new SqlCommand("SELECT TotalQuantity, AvailableQuantity FROM Books WHERE BookID = @BookID", conn))
                {
                    cmdRead.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                    using var r = cmdRead.ExecuteReader();
                    if (r.Read())
                    {
                        oldTotal = r.GetInt32(0);
                        oldAvailable = r.GetInt32(1);
                    }
                }

                int newTotal = popup.TotalQuantity;
                int borrowed = oldTotal - oldAvailable;

                if (newTotal < borrowed)
                {
                    MessageBox.Show(
                        $"Không thể giảm tổng số lượng xuống {newTotal}.\n" +
                        $"Hiện đang có {borrowed} cuốn đang được mượn.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newAvailable = newTotal - borrowed;

                using var cmd = new SqlCommand(
                    "UPDATE Books SET Title = @Title, Author = @Author, Category = @Category, " +
                    "TotalQuantity = @TotalQuantity, AvailableQuantity = @AvailableQuantity WHERE BookID = @BookID", conn);
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = popup.BookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = popup.Author;
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@TotalQuantity", SqlDbType.Int).Value = newTotal;
                cmd.Parameters.Add("@AvailableQuantity", SqlDbType.Int).Value = newAvailable;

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
        /// Loads pending requests into dgvyccd (tab "Yêu cầu chờ duyệt").
        /// </summary>
        private void LoadPendingRequests()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewAllRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = 0; // Pending

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvyccd.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvyccd.Columns)
                    col.Visible = false;

                if (dgvyccd.Columns.Contains("RequestID"))
                {
                    dgvyccd.Columns["RequestID"]!.Visible = true;
                    dgvyccd.Columns["RequestID"]!.HeaderText = "Mã yêu cầu";
                    dgvyccd.Columns["RequestID"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvyccd.Columns.Contains("Title"))
                {
                    dgvyccd.Columns["Title"]!.Visible = true;
                    dgvyccd.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvyccd.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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
    }
}

