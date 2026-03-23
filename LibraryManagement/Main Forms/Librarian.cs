using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using LibraryManagement;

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
            button11.Click += BtnAddBook_Click;
            button1.Click += BtnUpdateBook_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView1, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvBorrowed.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvBorrowed, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dataGridView2.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView2, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dataGridView3.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView3, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            RoleFormHelper.AddSearchBar(tabPage1, dataGridView1);
            RoleFormHelper.AddSearchBar(tabPage2, dgvBorrowed);
            RoleFormHelper.AddSearchBar(tabPage3, dataGridView2);
            RoleFormHelper.AddSearchBar(tabPage4, dataGridView3);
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
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần duyệt từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            int requestId = 0;
            string requestType = "";

            if (dataGridView1.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dataGridView1.Columns.Contains("Loại yêu cầu"))
                requestType = row.Cells["Loại yêu cầu"].Value?.ToString() ?? "";
            else if (dataGridView1.Columns.Contains("RequestType"))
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
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu cần từ chối từ tab 'Yêu cầu chờ duyệt'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            int requestId = 0;

            if (dataGridView1.Columns.Contains("RequestID"))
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

                using var cmd = new SqlCommand("sp_AddBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 300).Value = popup.BookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 200).Value = popup.Author;
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@TotalQuantity", SqlDbType.Int).Value = popup.TotalQuantity;

                var bookId = cmd.ExecuteScalar();

                MessageBox.Show($"Đã thêm sách thành công! (ID: {bookId})", "Thành công",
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
            if (dgvBorrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần cập nhật từ tab 'Sách trong thư viện'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBorrowed.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["BookID"].Value);

            using var popup = new FormBookInput();
            popup.Text = "Cập nhật sách";

            if (popup.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_UpdateBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 300).Value = popup.BookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 200).Value = popup.Author;
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@TotalQuantity", SqlDbType.Int).Value = popup.TotalQuantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    MessageBox.Show("Đã cập nhật sách thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadBooks();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cập nhật sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi:\n{ex.Message}", "Lỗi",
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

                dataGridView1.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                    col.Visible = false;

                if (dataGridView1.Columns.Contains("RequestID"))
                {
                    dataGridView1.Columns["RequestID"]!.Visible = true;
                    dataGridView1.Columns["RequestID"]!.HeaderText = "Mã yêu cầu";
                    dataGridView1.Columns["RequestID"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dataGridView1.Columns.Contains("Title"))
                {
                    dataGridView1.Columns["Title"]!.Visible = true;
                    dataGridView1.Columns["Title"]!.HeaderText = "Tên sách";
                    dataGridView1.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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

                dgvBorrowed.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dgvBorrowed.Columns)
                    col.Visible = false;

                if (dgvBorrowed.Columns.Contains("BookID"))
                {
                    dgvBorrowed.Columns["BookID"]!.Visible = true;
                    dgvBorrowed.Columns["BookID"]!.HeaderText = "Mã sách";
                    dgvBorrowed.Columns["BookID"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                if (dgvBorrowed.Columns.Contains("Title"))
                {
                    dgvBorrowed.Columns["Title"]!.Visible = true;
                    dgvBorrowed.Columns["Title"]!.HeaderText = "Tên sách";
                    dgvBorrowed.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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

                dataGridView2.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dataGridView2.Columns)
                    col.Visible = false;

                if (dataGridView2.Columns.Contains("Title"))
                {
                    dataGridView2.Columns["Title"]!.Visible = true;
                    dataGridView2.Columns["Title"]!.HeaderText = "Tên sách";
                    dataGridView2.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dataGridView2.Columns.Contains("DaysRemaining"))
                    dataGridView2.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dataGridView2.Columns.Contains("OverdueDays"))
                    dataGridView2.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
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

                dataGridView3.DataSource = dt;

                // Hide all columns, then show only essential ones
                foreach (DataGridViewColumn col in dataGridView3.Columns)
                    col.Visible = false;

                if (dataGridView3.Columns.Contains("Title"))
                {
                    dataGridView3.Columns["Title"]!.Visible = true;
                    dataGridView3.Columns["Title"]!.HeaderText = "Tên sách";
                    dataGridView3.Columns["Title"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (dataGridView3.Columns.Contains("DaysRemaining"))
                    dataGridView3.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dataGridView3.Columns.Contains("OverdueDays"))
                    dataGridView3.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";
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

