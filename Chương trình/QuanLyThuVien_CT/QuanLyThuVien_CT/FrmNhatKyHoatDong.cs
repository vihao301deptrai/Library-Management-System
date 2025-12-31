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
    public partial class FrmNhatKyHoatDong : Form
    {
        KetNoi kn = new KetNoi();

        public FrmNhatKyHoatDong()
        {
            InitializeComponent();
        }

        private void FrmNhatKyHoatDong_Load(object sender, EventArgs e)
        {
            // Mặc định lấy dữ liệu tháng này
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cbbHanhDong.SelectedIndex = 0; // Chọn ALL

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                Dictionary<string, object> p = new Dictionary<string, object>
                {
                    { "@TuNgay", dtpTuNgay.Value },
                    { "@DenNgay", dtpDenNgay.Value },
                    { "@TuKhoa", txtTuKhoa.Text.Trim() },
                    { "@HanhDong", cbbHanhDong.Text }
                };

                // Lưu ý: Đổi ExecuteSPQuery trong KetNoi để nhận Dictionary (nếu chưa có)
                // Hoặc dùng mảng SqlParameter thủ công ở đây:
                SqlParameter[] parameters = {
                    new SqlParameter("@TuNgay", dtpTuNgay.Value),
                    new SqlParameter("@DenNgay", dtpDenNgay.Value),
                    new SqlParameter("@TuKhoa", txtTuKhoa.Text.Trim()),
                    new SqlParameter("@HanhDong", cbbHanhDong.Text)
                };

                DataTable dt = kn.ExecuteSPQuery("sp_GetNhatKyHoatDong", parameters);
                dgvNhatKy.DataSource = dt;

                SetupGridView();
                lblTotal.Text = $"Tổng số bản ghi: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhật ký: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            if (dgvNhatKy.Columns.Count > 0)
            {
                dgvNhatKy.Columns["MaLS"].HeaderText = "ID";
                dgvNhatKy.Columns["TenTK"].HeaderText = "Tài Khoản";
                dgvNhatKy.Columns["ThoiGian"].HeaderText = "Thời Gian";
                dgvNhatKy.Columns["HanhDong"].HeaderText = "Hành Động";
                dgvNhatKy.Columns["BangTacDong"].HeaderText = "Bảng";
                dgvNhatKy.Columns["MaDoiTuong"].HeaderText = "Mã Đối Tượng";

                // Format thời gian hiển thị đủ ngày giờ
                dgvNhatKy.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

                // Tô màu hành động cho dễ nhìn (Optional)
                foreach (DataGridViewRow row in dgvNhatKy.Rows)
                {
                    // 1. Bỏ qua dòng trống cuối cùng (New Row)
                    if (row.IsNewRow) continue;

                    // 2. Lấy giá trị ô và kiểm tra NULL an toàn
                    // Dùng toán tử ?. để nếu Value null thì không gọi ToString
                    // Dùng ?? "" để nếu kết quả là null thì gán bằng chuỗi rỗng
                    string action = row.Cells["HanhDong"].Value?.ToString() ?? "";

                    // 3. Tô màu (So sánh không phân biệt hoa thường cho chắc)
                    if (action.Equals("DELETE", StringComparison.OrdinalIgnoreCase))
                    {
                        row.Cells["HanhDong"].Style.ForeColor = Color.Red;
                        row.Cells["HanhDong"].Style.Font = new Font(dgvNhatKy.Font, FontStyle.Bold); // Thêm in đậm cho dễ nhìn
                    }
                    else if (action.Equals("INSERT", StringComparison.OrdinalIgnoreCase))
                    {
                        row.Cells["HanhDong"].Style.ForeColor = Color.SeaGreen;
                        row.Cells["HanhDong"].Style.Font = new Font(dgvNhatKy.Font, FontStyle.Bold);
                    }
                    else if (action.Equals("UPDATE", StringComparison.OrdinalIgnoreCase))
                    {
                        row.Cells["HanhDong"].Style.ForeColor = Color.Orange;
                        row.Cells["HanhDong"].Style.Font = new Font(dgvNhatKy.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnXoaLog_Click(object sender, EventArgs e)
        {
            // Chỉ Quản lý mới được xóa log (Giả định)
            // if (HomeForm.ChucVu != "Quản lý") { MessageBox.Show("Bạn không có quyền!"); return; }

            DialogResult dr = MessageBox.Show(
                "Bạn có chắc muốn xóa nhật ký hoạt động cũ hơn 30 ngày không?\nHành động này không thể hoàn tác!",
                "Dọn dẹp hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    Dictionary<string, object> p = new Dictionary<string, object> { { "@DaysToKeep", 30 } };
                    kn.ExecuteSPNonQuery("sp_ClearOldLogs", p);

                    MessageBox.Show("Đã dọn dẹp nhật ký thành công!", "Thông báo");

                    // Ghi log hành động xóa log (Logception :))
                    Logger.GhiNhatKy("DELETE_LOG", "LichSuTruyCap", "System");

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
    }
}
