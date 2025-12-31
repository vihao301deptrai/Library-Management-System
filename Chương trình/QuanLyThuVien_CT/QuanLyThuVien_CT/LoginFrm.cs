using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class LoginFrm : Form
    {
        KetNoi kn;
        public LoginFrm()
        {
            InitializeComponent();
            kn = new KetNoi();
        }
        
        public static string gettk;

        private async Task<bool> KiemTraDangNhapAsync(string user, string pass, bool isQuanLy)
        {
            string sql = "";
            if (isQuanLy)
            {
                sql = @"SELECT COUNT(1) FROM Users u 
                        JOIN ThuThu t ON u.MaTT = t.MaTT 
                        WHERE u.TenTK = @tk AND u.MK = @mk AND t.Chucvu = N'Quản lý'";
            }
            else
            {
                sql = "SELECT COUNT(1) FROM Users WHERE TenTK = @tk AND MK = @mk";
            }

            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@tk", user),
                new SqlParameter("@mk", pass)
            };

            try
            {
                object result = await kn.ExecuteScalarAsync(sql, p);
                int count = result != null ? Convert.ToInt32(result) : 0;
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
                return false;
            }
        }

        private void LoginFrm_Load_1(object sender, EventArgs e)
        {
            txtMK2.PasswordChar = '●';
            picshow1.Visible = true;
            pichide1.Visible = false;
        }

        private async void button2_Click_1(object sender, EventArgs e)
        {
            // 1. Validate
            if (!rdql2.Checked && !rdnv2.Checked)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTK2.Text) || string.IsNullOrWhiteSpace(txtMK2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. UI Feedback
            btndnnew.Enabled = false;
            btndnnew.Text = "Đang kiểm tra...";
            Cursor = Cursors.WaitCursor;

            string user = txtTK2.Text.Trim();
            string pass = txtMK2.Text.Trim();
            bool isQuanLy = rdql2.Checked;

            try
            {
                // 3. Kiểm tra
                bool loginSuccess = await KiemTraDangNhapAsync(user, pass, isQuanLy);

                if (loginSuccess)
                {
                    gettk = user;
                    Logger.CurrentUser = txtTK2.Text.Trim();
                    Logger.GhiNhatKy("LOGIN", "Hệ thống", "", "Đăng nhập vào hệ thống");

                    // --- SỬA ĐỔI QUAN TRỌNG TẠI ĐÂY ---
                    // Không mở HomeForm ở đây nữa. Chỉ báo kết quả OK và đóng Login.
                    // Program.cs sẽ nhận được OK và mở HomeForm.

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    // ----------------------------------
                }
                else
                {
                    MessageBox.Show("Sai tài khoản, mật khẩu hoặc chức vụ!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
            finally
            {
                // Khôi phục trạng thái nút bấm
                btndnnew.Enabled = true;
                btndnnew.Text = "Đăng nhập";
                Cursor = Cursors.Default;
            }
        }

        private void pichide1_Click(object sender, EventArgs e)
        {
            txtMK2.PasswordChar = '●';
            picshow1.Visible = true;
            pichide1.Visible = false;
        }

        private void picshow1_Click(object sender, EventArgs e)
        {
            txtMK2.PasswordChar = '\0';
            picshow1.Visible = false;
            pichide1.Visible = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnqmknew_Click(object sender, EventArgs e)
        {
            // Mở Form Quên Mật Khẩu dưới dạng hộp thoại (Dialog)
            // Người dùng phải đóng form này mới quay lại được form đăng nhập
            FrmQuenMatKhau frm = new FrmQuenMatKhau();
            frm.ShowDialog();
        }
    }
}