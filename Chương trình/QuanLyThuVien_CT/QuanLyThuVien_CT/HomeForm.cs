using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        DataTable dta = new DataTable();
        KetNoi kn;

        private Form currentChildForm = null;
        // Trong HomeForm.cs

        // Trong HomeForm.cs

        public void MoFormCon(Form frmcon)
        {
            try
            {
                // 1. Đóng form con hiện tại nếu có
                if (currentChildForm != null)
                {
                    currentChildForm.Close();
                }

                currentChildForm = frmcon;
                frmcon.TopLevel = false;
                frmcon.FormBorderStyle = FormBorderStyle.None;
                frmcon.Dock = DockStyle.Fill;

                // 2. Clear panel chính
                panelFrm.Controls.Clear();
                panelFrm.Controls.Add(frmcon);
                panelFrm.Tag = frmcon;
                frmcon.BringToFront();

                // --- ĐIỂM SỬA CHỮA QUAN TRỌNG ---

                // Kiểm tra xem form có bị hủy (Disposed) chưa?
                // (Trường hợp form con tự gọi this.Close() ở sự kiện Load do không có quyền)
                if (!frmcon.IsDisposed)
                {
                    frmcon.Show();
                }
                else
                {
                    // NẾU FORM ĐÃ BỊ HỦY:
                    // Ta chỉ cần clear panel để màn hình trắng trơn hoặc hiện ảnh nền
                    // Không làm gì cả -> Tự động "im lặng"
                    panelFrm.Controls.Clear();

                    // Nếu muốn chuyên nghiệp hơn, có thể hiện lại ảnh nền (Logo)
                    if (pictureBox1 != null)
                    {
                        panelFrm.Controls.Add(pictureBox1);
                        pictureBox1.Dock = DockStyle.Fill;
                        pictureBox1.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                // 3. XỬ LÝ CATCH
                // Nếu lỗi là "Cannot access a disposed object", ta BỎ QUA không hiện MessageBox
                if (ex is ObjectDisposedException)
                {
                    return; // Im lặng thoát ra
                }

                // Chỉ hiện lỗi nếu đó là lỗi khác (Lỗi hệ thống thật sự)
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static string matt;

        private Button currentButton;

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    Color color = Color.FromArgb(19, 141, 117);
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;

                    // 2. Sửa: Sử dụng biến Font đã khai báo
                    currentButton.Font = activeFont;
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in panelMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(22, 160, 133);

                    // 3. Sửa: Sử dụng biến Font đã khai báo
                    previousBtn.Font = normalFont;
                }
            }
        }

        public static bool CheckQuyen(string maCN)
        {
            // 1. Kiểm tra xem đã đăng nhập chưa
            if (string.IsNullOrEmpty(HomeForm.matt)) return false;

            KetNoi kn = new KetNoi();

            // 2. Gọi SP kiểm tra
            string sql = $"EXEC sp_CheckQuyen '{HomeForm.matt}', '{maCN}'";

            try
            {
                object result = kn.ExecuteScalar1(sql);
                if (result != null && Convert.ToInt32(result) == 1)
                {
                    return true; // ĐƯỢC PHÉP
                }
            }
            catch { }

            return false; // BỊ CẤM
        }
        private readonly Font activeFont = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        private readonly Font normalFont = new Font("Segoe UI", 10.8F, FontStyle.Regular);

        private void FrmHome_Load(object sender, EventArgs e)
        {
            kn = new KetNoi();
            string tv = @"SELECT HoTenTT, ChucVu, Users.MaTT FROM Users JOIN ThuThu ON Users.MaTT = ThuThu.MaTT
            WHERE TenTK = '" + LoginFrm.gettk + "'";

            dta = kn.ExcuteQuery1(tv);

            if (dta.Rows.Count > 0)
            {
                string a = dta.Rows[0]["HoTenTT"].ToString().Trim();  // Lấy tên thủ thư
                string cv = dta.Rows[0]["ChucVu"].ToString().Trim();  // Lấy chức vụ
                matt = dta.Rows[0]["MaTT"].ToString().Trim();

                lb1.Text = a;
                lbtentk.Text = cv; // Hiển thị chức vụ lên label user

                // --- PHÂN QUYỀN ---
                if (cv == "Quản lý")
                {
                    // Nếu là Quản lý: Hiện tất cả
                    btntt.Visible = true;        // Quản lý thủ thư
                    btnnkhd.Visible = true;      // Nhật ký hoạt động
                    btnphanquyen.Visible = true; // Phân quyền
                    btnbcsmnn.Visible = true;    // Sao lưu (thường quản lý mới được làm)
                }
                else // Nếu là Nhân viên
                {
                    // Ẩn các chức năng quản trị hệ thống
                    btntt.Visible = false;
                    btnnkhd.Visible = false;
                    btnphanquyen.Visible = false;

                    // Tùy chọn: Có thể ẩn luôn nút Sao lưu nếu nhân viên không được phép
                    // btnbcsmnn.Visible = false; 
                }

                // Mở Dashboard mặc định khi vào
                btnbc_Click_1(btnbc, null);
            }
        }

        // --- CÁC SỰ KIỆN CLICK ---

        private void btnbc_Click_1(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmDashboard());
        }

        private void btnsach_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmSach());
        }

        private void btnphieumuon_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmPhieuMuon());
        }

        private void btndg_Click_1(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmDocGia());
        }

        private void btnkho_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmQLKho());
        }

        private void button3_Click_1(object sender, EventArgs e) // Nút Phạt
        {
            ActivateButton(sender);
            MoFormCon(new FrmPhieuPhat());
        }

        private void btnbcdg_Click_1(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmBCTK());
        }

        private void btntt_Click_1(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmThuThu());
        }

        private void btnnkhd_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            MoFormCon(new FrmNhatKyHoatDong());
        }

        private void button4_Click(object sender, EventArgs e) // Nút Phân quyền
        {
            ActivateButton(sender);
            MoFormCon(new FrmPhanQuyen());

        }

        private void button3_Click(object sender, EventArgs e) // Nút Sao lưu
        {
            ActivateButton(sender);
            FrmSaoluu frm = new FrmSaoluu();
            frm.ShowDialog();
        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
     );

            if (result == DialogResult.Yes)
            {
                Logger.GhiNhatKy("LOGOUT", "Hệ thống", Logger.CurrentUser);

                // Gán kết quả đặc biệt để Program.cs biết là muốn Đăng nhập lại
                this.DialogResult = DialogResult.Retry;

                this.Close(); // Đóng HomeForm, quyền điều khiển trả về Program.cs
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Code đổi mật khẩu
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Code xem hồ sơ
        }
    }
}