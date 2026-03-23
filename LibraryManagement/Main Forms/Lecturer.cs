using LibraryManagement.Main_Forms;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class Lecturer : Form
    {
        private readonly string _username;
        private int _userId;

        public Lecturer(string username)
        {
            InitializeComponent();
            _username = username;

            this.Load += Lecturer_Load;
            btnBorrow.Click += BtnMuon_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView1, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvBorrowed.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvBorrowed, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dataGridView2.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dataGridView2, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            dgvBorrowed.CellFormatting += (s, e) => RoleFormHelper.FormatBorrowedRow(dgvBorrowed, e);


        }

        private void Lecturer_Load(object? sender, EventArgs e)
        {
            try
            {
                _userId = Data.DatabaseHelper.GetUserIdByUsername(_username);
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

                RoleFormHelper.LoadAvailableBooks(dataGridView1);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMuon_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần mượn từ tab 'Sách có sẵn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["BookID"].Value);
            string bookTitle = row.Cells["Title"]?.Value?.ToString() ?? "";

            using var form = new FormBorrowInput(bookTitle);
            if (form.ShowDialog() != DialogResult.OK)
                return;

            int quantity = form.Quantity;

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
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

                RoleFormHelper.LoadAvailableBooks(dataGridView1);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);

            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTra_Click(object? sender, EventArgs e)
        {
            if (dgvBorrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBorrowed.SelectedRows[0];
            int requestId = 0;
            string bookTitle = "";

            // Extract RequestID and BookTitle from grid
            if (dgvBorrowed.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            if (dgvBorrowed.Columns.Contains("Title"))
                bookTitle = row.Cells["Title"]?.Value?.ToString() ?? "Unknown";

            if (requestId == 0)
            {
                MessageBox.Show("Không tìm thấy mã yêu cầu cho mục này.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm return
            var result = MessageBox.Show(
                $"Xác nhận trả sách: {bookTitle}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ReturnBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString() ?? "Sách đã được trả thành công!";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Refresh both grids
                RoleFormHelper.LoadAvailableBooks(dataGridView1);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);

            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi trả sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExtend_Click(object? sender, EventArgs e)
        {
            if (dgvBorrowed.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần gia hạn từ tab 'Sách đã mượn'.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBorrowed.SelectedRows[0];

            int bookId = 0;
            int requestId = 0;

            if (dgvBorrowed.Columns.Contains("BookID"))
                bookId = Convert.ToInt32(row.Cells["BookID"].Value);
            if (dgvBorrowed.Columns.Contains("RequestID"))
                requestId = Convert.ToInt32(row.Cells["RequestID"].Value);

            if (bookId == 0 && requestId > 0)
            {
                try
                {
                    using var connFetch = new SqlConnection(AppConfig.ConnectionString);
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
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "GiaHan";
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = 1;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);

            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu gia hạn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Lecturer_Load_1(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dgvBorrowed_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {
        }

        private void đôiMâtKhâuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePassword(_username))
            {
                changeForm.ShowDialog(this);
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer4_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void splitContainer5_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}

