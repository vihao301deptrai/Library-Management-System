using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmQuenMatKhau : Form
    {
        KetNoi kn = new KetNoi();

        public FrmQuenMatKhau()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- BƯỚC 1: XÁC THỰC TÀI KHOẢN ---
        private void btnXacThuc_Click(object sender, EventArgs e)
        {
            string tk = txtUser.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Email!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Sử dụng ExecuteSPQuery (nhận SqlParameter[]) để gọi SP lấy dữ liệu
                SqlParameter[] p = {
                    new SqlParameter("@TenTK", tk),
                    new SqlParameter("@Email", email)
                };

                DataTable dt = kn.ExecuteSPQuery("sp_VerifyAccount", p);

                if (dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Xác thực thành công! Vui lòng nhập mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Khóa phần trên, mở phần dưới
                    grpAuth.Enabled = false;
                    grpReset.Enabled = true;
                    txtNewPass.Focus();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc Email không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // --- BƯỚC 2: ĐỔI MẬT KHẨU ---
        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string newPass = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            if (string.IsNullOrEmpty(newPass) || newPass.Length < 5)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 5 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string tk = txtUser.Text.Trim();

                // Sử dụng ExecuteSPNonQuery (nhận Dictionary) để thực hiện UPDATE
                Dictionary<string, object> p = new Dictionary<string, object>
                {
                    { "@TenTK", tk },
                    { "@NewPass", newPass }
                };

                kn.ExecuteSPNonQuery("sp_ResetPassword", p);

                // Ghi Log (tùy chọn)
                Logger.GhiNhatKy("RESET_PASS", "Users", tk, "Khôi phục mật khẩu qua Email");

                MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }
    }
}