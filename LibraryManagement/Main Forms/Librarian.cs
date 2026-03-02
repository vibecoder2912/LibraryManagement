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

            // Gắn các sự kiện
            this.Load += Librarian_Load;
           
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

                // Mặc định hiển thị các yêu cầu chờ duyệt
                
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT XEM / LỌC
        // ════════════════════════════════════════════════════════════
        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT DUYỆT (Duyệt)
        // ════════════════════════════════════════════════════════════
        private void BtnDuyet_Click(object? sender, EventArgs e)
        {
           

         

            

            
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT TỪ CHỐI (Từ chối)
        // ════════════════════════════════════════════════════════════
        private void BtnTuChoi_Click(object? sender, EventArgs e)
        {
            
        }

        // ════════════════════════════════════════════════════════════
        //  NÚT LÀM MỚI
        // ════════════════════════════════════════════════════════════
        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadRequests();
        }

        // ════════════════════════════════════════════════════════════
        //  HÀM HỖ TRỢ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Tải các yêu cầu vào DataGridView dựa trên bộ lọc trạng thái đã chọn.
        /// Sử dụng stored procedure sp_ViewAllRequests cho tất cả các bộ lọc.
        /// </summary>
        private void LoadRequests()
        {
            
        }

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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
