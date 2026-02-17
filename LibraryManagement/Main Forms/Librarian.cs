using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

            // Wire up events
            this.Load += Librarian_Load;
            btnDuyet.Click += BtnDuyet_Click;
            btnTuChoi.Click += BtnTuChoi_Click;
            btnRefresh.Click += BtnRefresh_Click;
            logOutToolStripMenuItem.Click += LogOutToolStripMenuItem_Click;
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

                // Default to showing pending requests
                cbStatus.SelectedIndex = 1; // "Chờ duyệt"
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  VIEW / FILTER BUTTON
        // ════════════════════════════════════════════════════════════
        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        // ════════════════════════════════════════════════════════════
        //  APPROVE BUTTON (Duyệt)
        // ════════════════════════════════════════════════════════════
        private void BtnDuyet_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu để duyệt.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.CurrentRow.Cells["RequestID"].Value);
            string requestType = dgvRequests.CurrentRow.Cells["Loại yêu cầu"].Value?.ToString() ?? "";

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn duyệt yêu cầu #{requestId}?",
                "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                string spName;

                // Determine which stored procedure to use based on request type
                switch (requestType)
                {
                    case "Muon":
                        spName = "sp_ApproveBorrow";
                        break;
                    case "Tra":
                        spName = "sp_ApproveReturn";
                        break;
                    case "ThemSachMoi":
                    case "TaiBan":
                        // For new book / reprint requests, approve by setting status = 1
                        ApproveGenericRequest(conn, requestId);
                        LoadRequests();
                        return;
                    default:
                        MessageBox.Show("Loại yêu cầu không xác định.", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                using var cmd = new SqlCommand(spName, conn);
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

                LoadRequests();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi duyệt yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  REJECT BUTTON (Từ chối)
        // ════════════════════════════════════════════════════════════
        private void BtnTuChoi_Click(object? sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu để từ chối.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dgvRequests.CurrentRow.Cells["RequestID"].Value);

            // Ask for reason
            string? reason = ShowInputDialog("Nhập lý do từ chối:", "Từ chối yêu cầu");

            if (reason == null) return; // user cancelled

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_RejectRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
                cmd.Parameters.Add("@ApproverID", SqlDbType.Int).Value = _userId;
                cmd.Parameters.Add("@RejectReason", SqlDbType.NVarChar, 500).Value = reason;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string msg = reader["Message"]?.ToString() ?? "Đã từ chối";
                    MessageBox.Show(msg, "Đã từ chối",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadRequests();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi từ chối yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  REFRESH BUTTON
        // ════════════════════════════════════════════════════════════
        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadRequests();
        }

        // ════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Loads requests into the DataGridView based on the selected status filter.
        /// Uses sp_ViewAllRequests stored procedure for all filtering.
        /// </summary>
        private void LoadRequests()
        {
            try
            {
                int selectedIndex = cbStatus.SelectedIndex;

                using var conn = new SqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_ViewAllRequests", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Map combo index to status parameter
                int? statusFilter = selectedIndex switch
                {
                    0 => null,  // "Tất cả"
                    1 => 0,     // "Chờ duyệt"
                    2 => 1,     // "Đã duyệt"
                    3 => 2,     // "Từ chối"
                    _ => null
                };

                if (statusFilter.HasValue)
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = statusFilter.Value;
                else
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;

                cmd.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = DBNull.Value;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvRequests.DataSource = dt;
                dgvRequests.AutoResizeColumns();

                // Keep RequestID visible for approve/reject operations but make it small
                if (dgvRequests.Columns.Contains("RequestID"))
                {
                    dgvRequests.Columns["RequestID"]!.Width = 50;
                    dgvRequests.Columns["RequestID"]!.HeaderText = "ID";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi tải yêu cầu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Approves a ThemSachMoi or TaiBan request via sp_ApproveGenericRequest.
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
        /// Shows a simple input dialog and returns the entered text, or null if cancelled.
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
        //  LOGOUT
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
