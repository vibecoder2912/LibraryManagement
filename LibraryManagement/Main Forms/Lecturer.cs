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
            @"Server=DESKTOP-ASKNUO9;Database=LibraryManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _username;
        private int _userId;

        public Lecturer(string username)
        {
            InitializeComponent();
            _username = username;

            // Wire up events
            this.Load += Lecturer_Load;
            btnMuon.Click += BtnMuon_Click;
            btnTra.Click += BtnTra_Click;
            btnXem.Click += BtnXem_Click;
            btnThemSachMoi.Click += BtnThemSachMoi_Click;
            btnTaiBan.Click += BtnTaiBan_Click;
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
                    MessageBox.Show("Không tìm thấy thông tin người dùng.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                this.Text = $"Giảng viên - {_username}";

                LoadBooksCombo();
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
        //  BORROW BUTTON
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

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "Muon";

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests(null);
                LoadBooksCombo();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu mượn:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  RETURN BUTTON
        // ════════════════════════════════════════════════════════════
        private void BtnTra_Click(object? sender, EventArgs e)
        {
            if (cbBooks.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = (int)cbBooks.SelectedValue;

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "Tra";

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests(null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu trả:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  REQUEST NEW BOOK (ThemSachMoi)
        // ════════════════════════════════════════════════════════════
        private void BtnThemSachMoi_Click(object? sender, EventArgs e)
        {
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                MessageBox.Show("Vui lòng nhập mô tả yêu cầu (ít nhất 10 ký tự) trước khi gửi.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "ThemSachMoi";
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtDescription.Clear();
                LoadRequests(null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu thêm sách:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  REQUEST REPRINT (TaiBan)
        // ════════════════════════════════════════════════════════════
        private void BtnTaiBan_Click(object? sender, EventArgs e)
        {
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                MessageBox.Show("Vui lòng nhập mô tả yêu cầu tái bản (ít nhất 10 ký tự).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_SubmitRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SenderID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = "TaiBan";
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"].ToString()!;
                    MessageBox.Show(msg, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtDescription.Clear();
                LoadRequests(null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi gửi yêu cầu tái bản:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  VIEW / FILTER BUTTON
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
        //  LOGOUT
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
        //  HELPERS
        // ════════════════════════════════════════════════════════════
        private void LoadBooksCombo()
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

        private void btnTaiBan_Click_1(object sender, EventArgs e)
        {
            FormBookInput popup = new FormBookInput();

            if (popup.ShowDialog() == DialogResult.OK)
            {
                // Lấy dữ liệu từ popup
                string title = popup.BookTitle;
                string author = popup.Author;
                string category = popup.Category;
                int quantity = popup.TotalQuantity;

                // Gửi xuống database (ví dụ gọi procedure)
                MessageBox.Show("Đã gửi yêu cầu thêm sách!");
            }
        }

        private void btnThemSachMoi_Click_1(object sender, EventArgs e)
        {
            FormBookInput popup = new FormBookInput();

            if (popup.ShowDialog() == DialogResult.OK)
            {
                // Lấy dữ liệu từ popup
                string title = popup.BookTitle;
                string author = popup.Author;
                string category = popup.Category;
                int quantity = popup.TotalQuantity;

                // Gửi xuống database (ví dụ gọi procedure)
                MessageBox.Show("Đã gửi yêu cầu thêm sách!");
            }
        }
    }
}
