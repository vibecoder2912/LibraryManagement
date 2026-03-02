using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

            // Gắn các sự kiện
            this.Load += Student_Load;
            btnMuon.Click += BtnMuon_Click;
            btnTra.Click += BtnTra_Click;
            btnXem.Click += BtnXem_Click;
            dgvRequests.CellFormatting += DgvRequests_CellFormatting;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void DgvRequests_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRequests.Rows[e.RowIndex].Cells["Loại yêu cầu"].Value?.ToString() == "Muon" &&
                dgvRequests.Rows[e.RowIndex].Cells["Trạng thái"].Value?.ToString() == "Đã duyệt")
            {
                var daysRemainingCell = dgvRequests.Rows[e.RowIndex].Cells["DaysRemaining"].Value;
                var overdueDaysCell = dgvRequests.Rows[e.RowIndex].Cells["OverdueDays"].Value;

                if (overdueDaysCell != DBNull.Value && overdueDaysCell != null)
                {
                    int overdueDays = Convert.ToInt32(overdueDaysCell);
                    if (overdueDays > 0)
                    {
                        dgvRequests.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                        return;
                    }
                }

                if (daysRemainingCell != DBNull.Value && daysRemainingCell != null)
                {
                    int daysRemaining = Convert.ToInt32(daysRemainingCell);
                    if (daysRemaining <= 1)
                    {
                        dgvRequests.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                    else
                    {
                        dgvRequests.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                }
            }
        }

        // ════════════════════════════════════════════════════════════
        //  FORM LOAD — lấy UserID, điền combobox, tải dữ liệu
        // ════════════════════════════════════════════════════════════
        private void Student_Load(object? sender, EventArgs e)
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

                LoadBooksCombo();
                LoadBorrowedBooksCombo();
                LoadStatusFilter();
                LoadRequests(null); // tải tất cả
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT MƯỢN SÁCH
        // ════════════════════════════════════════════════════════════
        private void BtnMuon_Click(object? sender, EventArgs e)
        {
            if (cbBooks.SelectedValue == null || cbBooks.SelectedValue is not int)
            {
                MessageBox.Show("Vui lòng chọn sách cần mượn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = (int)cbBooks.SelectedValue;
            string bookTitle = cbBooks.Text;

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

                LoadRequests(null);
                LoadBooksCombo(); // làm mới số lượng có sẵn
                LoadBorrowedBooksCombo(); // làm mới danh sách đã mượn
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT TRẢ SÁCH — sử dụng danh sách sách đã mượn
        // ════════════════════════════════════════════════════════════
        private void BtnTra_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu mượn sách đã duyệt từ danh sách để trả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvRequests.SelectedRows[0];
            string requestType = row.Cells["Loại yêu cầu"].Value?.ToString() ?? "";
            string status = row.Cells["Trạng thái"].Value?.ToString() ?? "";

            if (requestType != "Muon" || status != "Đã duyệt")
            {
                MessageBox.Show("Chỉ có thể trả sách từ các yêu cầu mượn đã được duyệt.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chúng ta cần BookID. Vì nó không có trực tiếp trong lưới, chúng ta có thể cần lấy nó hoặc thêm vào lưới.
            // Giả sử chúng ta có thể lấy nó từ RequestID.
            int requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            int quantity = Convert.ToInt32(row.Cells["Số lượng YC"].Value);

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                // Lấy BookID từ RequestID
                int bookId = 0;
                using (var cmdGetBook = new SqlCommand("SELECT BookID FROM Requests WHERE RequestID = @RequestID", conn))
                {
                    cmdGetBook.Parameters.AddWithValue("@RequestID", requestId);
                    var result = cmdGetBook.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        bookId = Convert.ToInt32(result);
                    }
                }

                if (bookId == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin sách cho yêu cầu này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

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

                LoadRequests(null);
                LoadBorrowedBooksCombo();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu trả:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT XEM / LỌC
        // ════════════════════════════════════════════════════════════
        private void BtnXem_Click(object? sender, EventArgs e)
        {
            int? statusFilter = cbStatus.SelectedIndex switch
            {
                0 => null,  // "Tất cả"
                1 => 0,     // "Chờ duyệt"
                2 => 1,     // "Đã duyệt"
                3 => 2,     // "Từ chối"
                _ => null
            };

            LoadRequests(statusFilter);
        }

        // ════════════════════════════════════════════════════════════
        //  HÀM HỖ TRỢ
        // ════════════════════════════════════════════════════════════
        private void LoadBooksCombo()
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

                cbBooks.DataSource = dt;
                cbBooks.DisplayMember = "Display";
                cbBooks.ValueMember = "BookID";

                if (dt.Rows.Count == 0)
                    cbBooks.Text = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBorrowedBooksCombo()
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

                cbBorrowedBooks.DataSource = dt;
                cbBorrowedBooks.DisplayMember = "Display";
                cbBorrowedBooks.ValueMember = "BookID";

                if (dt.Rows.Count == 0)
                    cbBorrowedBooks.Text = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải sách đang mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatusFilter()
        {
            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối" });
            cbStatus.SelectedIndex = 0;
        }

        private void LoadRequests(int? status)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewMyRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = _userId;

                if (status.HasValue)
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status.Value;
                else
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvRequests.DataSource = dt;
                dgvRequests.AutoResizeColumns();

                if (dgvRequests.Columns.Contains("DaysRemaining"))
                    dgvRequests.Columns["DaysRemaining"]!.HeaderText = "Số ngày đến hạn";
                if (dgvRequests.Columns.Contains("OverdueDays"))
                    dgvRequests.Columns["OverdueDays"]!.HeaderText = "Số ngày trễ";

                // Ẩn cột RequestID thô
                if (dgvRequests.Columns.Contains("RequestID"))
                    dgvRequests.Columns["RequestID"]!.Visible = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void Student_Load_1(object sender, EventArgs e)
        {

        }
    }
}
