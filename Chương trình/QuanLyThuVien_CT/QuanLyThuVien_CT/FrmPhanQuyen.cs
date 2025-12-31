using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmPhanQuyen : Form
    {
        KetNoi kn = new KetNoi();

        public FrmPhanQuyen()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            this.Load += FrmPhanQuyen_Load;
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
            btnLuu.Click += BtnLuu_Click;
        }

        private void FrmPhanQuyen_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Tạo cấu trúc cột cho Grid Ma Trận (Code tay để kiểm soát tốt hơn Designer)
                SetupMatrixColumns();

                // 2. Load danh sách Nhân viên
                LoadDSNhanVien();

                // 3. Load khung sườn Chức năng (Các dòng của Grid)
                LoadMatrixRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải form: " + ex.Message);
            }
        }

        private void SetupMatrixColumns()
        {
            dgvMatrix.Columns.Clear();

            // Cột Tên Nhóm Chức Năng (Readonly)
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "colTenNhom";
            colName.HeaderText = "Nhóm Chức Năng";
            colName.ReadOnly = true;
            colName.Width = 250;
            colName.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMatrix.Columns.Add(colName);

            // Các cột Checkbox: XEM, THEM, SUA, XOA
            string[] actions = { "XEM", "THEM", "SUA", "XOA" };
            string[] headers = { "Xem", "Thêm", "Sửa", "Xóa" };

            for (int i = 0; i < actions.Length; i++)
            {
                DataGridViewCheckBoxColumn col = new DataGridViewCheckBoxColumn();
                col.Name = "col_" + actions[i]; // Tên cột: col_XEM, col_THEM...
                col.HeaderText = headers[i];
                col.Width = 80;
                dgvMatrix.Columns.Add(col);
            }
        }

        private void LoadDSNhanVien()
        {
            // Chỉ lấy nhân viên, Quản lý mặc định full quyền không cần phân
            string sql = "SELECT MaTT, HoTenTT FROM ThuThu WHERE ChucVu = N'Nhân viên'";
            DataTable dt = kn.ExcuteQuery1(sql);
            dgvNhanVien.DataSource = dt;

            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["MaTT"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["MaTT"].Width = 80;
                dgvNhanVien.Columns["HoTenTT"].HeaderText = "Họ Tên";
            }
        }

        private void LoadMatrixRows()
        {
            // Lấy danh sách các Nhóm chức năng duy nhất từ DB để tạo dòng
            string sql = "SELECT DISTINCT NhomChucNang FROM DM_ChucNang ORDER BY NhomChucNang";
            DataTable dt = kn.ExcuteQuery1(sql);

            dgvMatrix.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                string nhom = row["NhomChucNang"].ToString();

                // Thêm dòng mới
                int idx = dgvMatrix.Rows.Add();
                dgvMatrix.Rows[idx].Cells["colTenNhom"].Value = nhom;

                // Lưu Mã Nhóm (Ví dụ: SACH, DG, KHO) vào Tag của dòng để sau này ghép chuỗi
                // Ta cần mapping ngược: "Quản lý Sách" -> "SACH"
                // Cách đơn giản nhất là dựa vào dữ liệu load từ SP GetPhanQuyen
                dgvMatrix.Rows[idx].Tag = GetMaNhomFromTen(nhom);

                // Mặc định disable các ô check, tí nữa load quyền của NV sẽ enable ô nào có thật
                DisableRowCells(idx);
            }
        }

        // Hàm phụ trợ map Tên nhóm sang Mã nhóm (Hardcode tạm thời hoặc lấy từ DB chuẩn hơn)
        private string GetMaNhomFromTen(string tenNhom)
        {
            if (tenNhom == "Quản lý Sách") return "SACH";
            if (tenNhom == "Quản lý Độc giả") return "DG";
            if (tenNhom == "Quản lý Kho") return "KHO";
            if (tenNhom == "Quản lý Mượn Trả") return "MT";
            if (tenNhom == "Quản lý Phạt") return "PHAT";
            if (tenNhom == "Báo cáo Thống kê") return "BC";
            if (tenNhom == "Hệ thống") return "NK";
            if (tenNhom == "Quản lý Nhân sự") return "TT";
            return "";
        }

        private void DisableRowCells(int rowIdx)
        {
            for (int i = 1; i < dgvMatrix.Columns.Count; i++) // Bỏ qua cột 0 (Tên)
            {
                DataGridViewCell cell = dgvMatrix.Rows[rowIdx].Cells[i];
                cell.ReadOnly = true;
                cell.Style.BackColor = Color.WhiteSmoke;
                cell.Style.ForeColor = Color.Transparent;
                cell.Value = false;
            }
        }

        // --- SỰ KIỆN CHỌN NHÂN VIÊN ---
        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNhanVien.CurrentRow != null)
            {
                string maTT = dgvNhanVien.CurrentRow.Cells["MaTT"].Value.ToString();
                LoadQuyenChiTiet(maTT);
            }
        }

        private void LoadQuyenChiTiet(string maTT)
        {
            // Reset grid về trắng
            foreach (DataGridViewRow r in dgvMatrix.Rows) DisableRowCells(r.Index);

            // Gọi SP lấy quyền
            SqlParameter[] p = { new SqlParameter("@MaTT", maTT) };
            DataTable dtQuyen = kn.ExecuteSPQuery("sp_GetPhanQuyenByMaTT", p);

            // Duyệt data trả về để tích vào ô tương ứng
            foreach (DataRow row in dtQuyen.Rows)
            {
                string maNhom = row["MaNhom"].ToString(); // Ví dụ: SACH
                string hanhDong = row["HanhDong"].ToString(); // Ví dụ: XEM, THEM...
                bool coQuyen = Convert.ToBoolean(row["CoQuyen"]);

                // Tìm dòng tương ứng với Mã Nhóm
                foreach (DataGridViewRow gridRow in dgvMatrix.Rows)
                {
                    if (gridRow.Tag != null && gridRow.Tag.ToString() == maNhom)
                    {
                        // Tìm cột tương ứng với Hành động
                        string colName = "col_" + hanhDong;
                        if (dgvMatrix.Columns.Contains(colName))
                        {
                            DataGridViewCell cell = gridRow.Cells[colName];

                            // Enable ô này lên (vì chức năng này có tồn tại trong DB)
                            cell.ReadOnly = false;
                            cell.Style.BackColor = Color.White;

                            // Set giá trị
                            cell.Value = coQuyen;
                        }
                        break;
                    }
                }
            }
        }

        // --- SỰ KIỆN LƯU ---
        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Chưa chọn nhân viên!", "Cảnh báo");
                return;
            }

            string maTT = dgvNhanVien.CurrentRow.Cells["MaTT"].Value.ToString();
            int count = 0;

            try
            {
                // Duyệt qua từng ô trong Matrix
                foreach (DataGridViewRow row in dgvMatrix.Rows)
                {
                    if (row.Tag == null) continue;
                    string maNhom = row.Tag.ToString(); // SACH

                    // Duyệt các cột Checkbox (từ index 1 đến hết)
                    for (int i = 1; i < dgvMatrix.Columns.Count; i++)
                    {
                        DataGridViewCell cell = row.Cells[i];

                        // Chỉ lưu những ô không bị ReadOnly (tức là chức năng có thật)
                        if (cell.ReadOnly == false)
                        {
                            bool isChecked = Convert.ToBoolean(cell.Value);

                            // Tái tạo lại Mã Chức Năng: MA_NHOM + "_" + HANH_DONG
                            // Tên cột là "col_XEM" -> lấy phần sau dấu _
                            string colName = dgvMatrix.Columns[i].Name; // col_XEM
                            string hanhDong = colName.Substring(4); // XEM
                            string maCN = maNhom + "_" + hanhDong; // SACH_XEM

                            // Gọi SP Lưu
                            Dictionary<string, object> p = new Dictionary<string, object>();
                            p.Add("@MaTT", maTT);
                            p.Add("@MaCN", maCN);
                            p.Add("@CoQuyen", isChecked);

                            kn.ExecuteSPNonQuery("sp_SavePhanQuyen", p);
                            count++;
                        }
                    }
                }

                Logger.GhiNhatKy("GRANT", "PhanQuyen", maTT);
                MessageBox.Show("Đã cập nhật quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu quyền: " + ex.Message);
            }
        }
    }
}