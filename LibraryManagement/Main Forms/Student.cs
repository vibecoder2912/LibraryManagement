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
        private readonly string _username;
        private int _userId;
        private DataGridView dgvHistory;

        public Student(string username)
        {
            InitializeComponent();
            _username = username;

            btnBorrow.Click += BtnMuon_Click;
            btnReturn.Click += BtnTra_Click;
            logouttsmi.Click += (s, e) => RoleFormHelper.Logout(this);

            dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowed.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAvailable.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvAvailable, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);
            dgvBorrowed.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvBorrowed, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            dgvBorrowed.CellFormatting += (s, e) => RoleFormHelper.FormatBorrowedRow(dgvBorrowed, e);

            // Add History tab
            var tabHistory = new TabPage("Lịch sử mượn");
            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            tabHistory.Controls.Add(dgvHistory);
            tabControl1.TabPages.Add(tabHistory);

            dgvHistory.SelectionChanged += (s, e) =>
                RoleFormHelper.PopulateDetailFromGrid(dgvHistory, txtBookId, txtTitle, txtAuthor, txtCategory, txtBorrowDate, txtReturnDate, txtStatus);

            RoleFormHelper.AddSearchBar(tabPage1, dgvAvailable);
            RoleFormHelper.AddSearchBar(tabPage2, dgvBorrowed);
            RoleFormHelper.AddSearchBar(tabHistory, dgvHistory);
        }

        private void Student_Load_1(object sender, EventArgs e)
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

                this.Text = $"Sinh viên - {_username}";

                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);
                LoadHistory();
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

            if (bookId == 0 && requestId > 0)
            {
                try
                {
                    using var connFetch = new SqlConnection(AppConfig.ConnectionString);
                    connFetch.Open();
                    using var cmdGetBook = new SqlCommand("SELECT BookID FROM Requests WHERE RequestID = @RequestID", connFetch);
                    cmdGetBook.Parameters.AddWithValue("@RequestID", requestId);
                    var res = cmdGetBook.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        bookId = Convert.ToInt32(res);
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
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "Tra";
                cmd.Parameters.Add("@RequestedQuantity", SqlDbType.Int).Value = quantity;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Thành công";
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                RoleFormHelper.LoadAvailableBooks(dgvAvailable);
                RoleFormHelper.LoadBorrowedBooks(dgvBorrowed, _userId);
                LoadHistory();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu trả:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            try
            {
                var dt = Data.DatabaseHelper.ExecuteStoredProcedure("sp_ViewMyRequests",
                    Data.DatabaseHelper.Param("@UserID", SqlDbType.Int, _userId),
                    Data.DatabaseHelper.Param("@Status", SqlDbType.Int, null));

                dgvHistory.DataSource = dt;

                foreach (DataGridViewColumn col in dgvHistory.Columns)
                    col.Visible = false;

                if (dgvHistory.Columns.Contains("Tên sách"))
                {
                    dgvHistory.Columns["Tên sách"]!.Visible = true;
                    dgvHistory.Columns["Tên sách"]!.HeaderText = "Tên sách";
                    dgvHistory.Columns["Tên sách"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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

        private void đôiMâtKhâuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePassword(_username))
            {
                changeForm.ShowDialog(this);
            }
        }
    }
}

