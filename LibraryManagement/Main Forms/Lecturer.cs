using LibraryManagement.Main_Forms;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class Lecturer : Form
    {
        private const string ConnectionString =
              @"Server=.\SQLEXPRESS;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _username;
        private int _userId;

        public Lecturer(string username)
        {
            InitializeComponent();
            _username = username;

            // Gắn các sự kiện
            this.Load += Lecturer_Load;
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
        //  FORM LOAD
        // ════════════════════════════════════════════════════════════
        private void Lecturer_Load(object? sender, EventArgs e)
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

                this.Text = $"Giảng viên - {_username}";

                LoadBooksCombo();
                LoadBorrowedBooksCombo();
                LoadStatusFilter();
                LoadRequests(null);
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
            if (cbBooks.SelectedValue == null)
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
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests(null);
                LoadBooksCombo();
                LoadBorrowedBooksCombo();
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
                    string msg = reader["Message"].ToString()!;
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
        //  ĐĂNG XUẤT
        // ════════════════════════════════════════════════════════════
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

        private void label1_Click(object sender, EventArgs e)
        {
            // no-op (designer event stub)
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

        /// <summary>
        /// Hiển thị hộp thoại nhập liệu đơn giản và trả về văn bản của người dùng, hoặc null nếu bị hủy.
        /// </summary>
        private static string? ShowInputDialog(string prompt, string title)
        {
            using var form = new Form();
            form.Text = title;
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.ClientSize = new Size(350, 140);

            var lblPrompt = new Label { Text = prompt, Left = 10, Top = 10, Width = 330, Height = 50 };
            var txtInput = new TextBox { Left = 10, Top = 65, Width = 320, Text = "1" };
            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 160, Top = 100, Width = 80 };
            var btnCancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Left = 250, Top = 100, Width = 80 };

            form.Controls.AddRange(new Control[] { lblPrompt, txtInput, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form.ShowDialog() == DialogResult.OK ? txtInput.Text : null;
        }

        // ════════════════════════════════════════════════════════════
        //  YÊU CẦU TÁI BẢN (TaiBan) — chọn sách hiện có + số lượng
        // ════════════════════════════════════════════════════════════
        private void btnTaiBan_Click_1(object sender, EventArgs e)
        {
            // For reprints, user selects from existing library books
            if (cbBooks.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần tái bản từ danh sách.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = (int)cbBooks.SelectedValue;
            DataRowView? row = cbBooks.SelectedItem as DataRowView;
            if (row == null) return;

            string bookTitle = row["Title"].ToString() ?? "";
            string bookAuthor = row["Author"].ToString() ?? "";
            string bookDisplay = cbBooks.Text;

            // Ask for quantity via a simple input dialog
            string? quantityInput = ShowInputDialog(
                $"Nhập số lượng tái bản cho:\n{bookDisplay}",
                "Yêu cầu tái bản");

            if (string.IsNullOrWhiteSpace(quantityInput)) return;

            if (!int.TryParse(quantityInput, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên > 0!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the book's title from the display text for the Description field
            string description = $"Yêu cầu tái bản: {bookDisplay} x{quantity}";

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "TaiBan";
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description;
                cmd.Parameters.Add("@RequestedTitle", SqlDbType.NVarChar, 200).Value = bookTitle;
                cmd.Parameters.Add("@RequestedAuthor", SqlDbType.NVarChar, 100).Value = bookAuthor;
                cmd.Parameters.Add("@RequestedCategory", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = quantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests(null);
                LoadBooksCombo();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu tái bản:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  YÊU CẦU SÁCH MỚI (ThemSachMoi) — qua popup
        // ════════════════════════════════════════════════════════════
        private void btnThemSachMoi_Click_1(object sender, EventArgs e)
        {
            using var popup = new FormBookInput();
            popup.Text = "Yêu cầu thêm sách mới";

            if (popup.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "ThemSachMoi";
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                    $"Thêm sách mới: {popup.BookTitle} - {popup.Author}";
                cmd.Parameters.Add("@RequestedTitle", SqlDbType.NVarChar, 200).Value = popup.BookTitle;
                cmd.Parameters.Add("@RequestedAuthor", SqlDbType.NVarChar, 100).Value = popup.Author;
                cmd.Parameters.Add("@RequestedCategory", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(popup.Category) ? (object)DBNull.Value : popup.Category;
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = popup.TotalQuantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests(null);
                LoadBooksCombo();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu thêm sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
