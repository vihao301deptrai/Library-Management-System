using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmPhieuPhat : Form
    {
        KetNoi kn = new KetNoi();

        // Biến quan trọng: Lưu giá gốc của sách đang được xử lý
        private decimal _giaSachHienTai = 0;
        private bool _dangLoadDuLieu = false;

        public FrmPhieuPhat()
        {
            InitializeComponent();
        }

        private void FrmPhieuPhat_Load(object sender, EventArgs e)
        {
            if (HomeForm.CheckQuyen("PHAT_XEM") == false)
            {
                this.Close();
                return;
            }

            // 2. Ẩn/Hiện nút theo quyền
            // Nếu không có quyền thêm -> Ẩn nút Thêm & nút Tìm Phiếu (để thêm)
            if (HomeForm.CheckQuyen("PHAT_THEM") == false)
            {
                btnThem.Visible = false;
                btnTimPhieu.Visible = false;
            }

            // Nếu không có quyền Sửa -> Ẩn nút Sửa
            if (HomeForm.CheckQuyen("PHAT_SUA") == false)
            {
                btnSua.Visible = false;
                // Khóa luôn checkbox thanh toán nếu không được sửa
                chkDaDongPhat.Enabled = false;
            }

            // Nếu không có quyền Xóa -> Ẩn nút Xóa
            if (HomeForm.CheckQuyen("PHAT_XOA") == false)
            {
                btnXoa.Visible = false;
            }


            try
            {
                _dangLoadDuLieu = true;

                dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
                dtpDenNgay.Value = DateTime.Now;

                SetControlState_View();

                LoadComboBoxLoi();
                LoadComboBoxTrangThai();

                // Mặc định load tất cả
                TimKiem(null, null, null, -1);

                SetupGridView();

                this.cboLoiViPham.SelectedIndexChanged -= cboLoiViPham_SelectedIndexChanged;
                this.cboLoiViPham.SelectedIndexChanged += cboLoiViPham_SelectedIndexChanged;

                _dangLoadDuLieu = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải form: " + ex.Message);
            }
        }

        // --- HÀM HỖ TRỢ ---
        private void SetControlState_View()
        {
            txtMaPP.Enabled = false;
            txtmatt.Enabled = false;
            txtTenTT.Enabled = false;
            txtMaPM.Enabled = false;
            txtMaBS.Enabled = false;
            txtTenSach.Enabled = false;
            txtBarcode.Enabled = false;
            txtMaDG.Enabled = false;
            txtTenDG.Enabled = false;
            txtSoTien.Enabled = false;

            cboLoiViPham.Enabled = false;
            dtpNgayTao.Enabled = false;
            chkDaDongPhat.Enabled = false;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadComboBoxLoi()
        {
            string sql = "SELECT MaLoi, TenLoi, MucPhat, LOAILOI FROM DSLoiViPham";
            DataTable dt = kn.ExecuteQuery(sql);
            cboLoiViPham.DataSource = dt;
            cboLoiViPham.DisplayMember = "TenLoi";
            cboLoiViPham.ValueMember = "MaLoi";
            cboLoiViPham.SelectedIndex = -1;
        }

        private void LoadComboBoxTrangThai()
        {
            Dictionary<int, string> comboSource = new Dictionary<int, string>();
            comboSource.Add(-1, "Tất cả");
            comboSource.Add(0, "Chưa đóng tiền");
            comboSource.Add(1, "Đã đóng tiền");

            cboTimTrangThai.DataSource = new BindingSource(comboSource, null);
            cboTimTrangThai.DisplayMember = "Value";
            cboTimTrangThai.ValueMember = "Key";
            cboTimTrangThai.SelectedIndex = 0;
        }

        private void LoadDataGrid()
        {
            btnTimKiem_Click(null, null);
        }

        private void TimKiem(DateTime? tuNgay, DateTime? denNgay, string tuKhoa, int trangThai)
        {
            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@TuNgay", tuNgay == null ? (object)DBNull.Value : tuNgay),
                    new SqlParameter("@DenNgay", denNgay == null ? (object)DBNull.Value : denNgay),
                    new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? (object)DBNull.Value : tuKhoa),
                    new SqlParameter("@TrangThai", trangThai)
                };

                DataTable dt = kn.ExecuteSPQuery("sp_TimKiemPhieuPhat", p);
                dgvPhieuPhat.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            if (dgvPhieuPhat.Rows.Count > 0)
            {
                if (dgvPhieuPhat.Columns.Contains("MaPP")) dgvPhieuPhat.Columns["MaPP"].HeaderText = "Mã Phiếu";
                if (dgvPhieuPhat.Columns.Contains("NgayTao")) dgvPhieuPhat.Columns["NgayTao"].HeaderText = "Ngày Lập";
                if (dgvPhieuPhat.Columns.Contains("HoTen")) dgvPhieuPhat.Columns["HoTen"].HeaderText = "Độc Giả";
                if (dgvPhieuPhat.Columns.Contains("TenDS")) dgvPhieuPhat.Columns["TenDS"].HeaderText = "Tên Sách";
                if (dgvPhieuPhat.Columns.Contains("TenLoi")) dgvPhieuPhat.Columns["TenLoi"].HeaderText = "Lỗi Vi Phạm";

                if (dgvPhieuPhat.Columns.Contains("SoTienPhat"))
                {
                    dgvPhieuPhat.Columns["SoTienPhat"].HeaderText = "Tiền Phạt";
                    dgvPhieuPhat.Columns["SoTienPhat"].DefaultCellStyle.Format = "N0";
                    dgvPhieuPhat.Columns["SoTienPhat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (dgvPhieuPhat.Columns.Contains("TrangThaiThanhToan"))
                    dgvPhieuPhat.Columns["TrangThaiThanhToan"].HeaderText = "Đã Đóng Tiền";

                string[] colsToHide = { "MaPM", "MaBS", "MaLoi", "LOAILOI", "MaDG", "Matt", "HoTenTT", "GiaNhapGoc" };
                foreach (string col in colsToHide)
                {
                    if (dgvPhieuPhat.Columns.Contains(col)) dgvPhieuPhat.Columns[col].Visible = false;
                }
                dgvPhieuPhat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void dgvPhieuPhat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPhieuPhat.CurrentRow != null)
            {
                _dangLoadDuLieu = true;

                DataGridViewRow row = dgvPhieuPhat.CurrentRow;

                txtMaPP.Text = row.Cells["MaPP"].Value.ToString();
                txtMaPM.Text = row.Cells["MaPM"].Value.ToString();
                txtMaBS.Text = row.Cells["MaBS"].Value.ToString();
                txtmatt.Text = row.Cells["MaTT"].Value.ToString();

                if (dgvPhieuPhat.Columns.Contains("HoTenTT")) txtTenTT.Text = row.Cells["HoTenTT"].Value.ToString();
                if (dgvPhieuPhat.Columns.Contains("TenDS")) txtTenSach.Text = row.Cells["TenDS"].Value.ToString();
                if (dgvPhieuPhat.Columns.Contains("HoTen")) txtTenDG.Text = row.Cells["HoTen"].Value.ToString();
                if (dgvPhieuPhat.Columns.Contains("Barcode")) txtBarcode.Text = row.Cells["Barcode"].Value.ToString();
                if (dgvPhieuPhat.Columns.Contains("MaDG")) txtMaDG.Text = row.Cells["MaDG"].Value.ToString();

                if (dgvPhieuPhat.Columns.Contains("GiaNhapGoc") && row.Cells["GiaNhapGoc"].Value != DBNull.Value)
                {
                    _giaSachHienTai = Convert.ToDecimal(row.Cells["GiaNhapGoc"].Value);
                }
                else
                {
                    _giaSachHienTai = 0;
                }

                if (row.Cells["MaLoi"].Value != DBNull.Value)
                    cboLoiViPham.SelectedValue = row.Cells["MaLoi"].Value.ToString();

                if (row.Cells["SoTienPhat"].Value != DBNull.Value)
                    txtSoTien.Text = decimal.Parse(row.Cells["SoTienPhat"].Value.ToString()).ToString("N0");

                if (row.Cells["TrangThaiThanhToan"].Value != DBNull.Value)
                    chkDaDongPhat.Checked = Convert.ToBoolean(row.Cells["TrangThaiThanhToan"].Value);
                else
                    chkDaDongPhat.Checked = false;

                cboLoiViPham.Enabled = true;
                dtpNgayTao.Enabled = true;
                chkDaDongPhat.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;

                _dangLoadDuLieu = false;
            }
        }

        private void cboLoiViPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangLoadDuLieu) return;
            TinhTienPhat();
        }

        private void TinhTienPhat()
        {
            if (cboLoiViPham.SelectedIndex == -1)
            {
                txtSoTien.Text = "0";
                return;
            }

            DataRowView row = cboLoiViPham.SelectedItem as DataRowView;
            if (row != null)
            {
                string tenLoi = row["TenLoi"].ToString().ToLower();
                string loaiLoi = row["LOAILOI"].ToString();
                decimal mucPhat = row["MucPhat"] != DBNull.Value ? Convert.ToDecimal(row["MucPhat"]) : 0;

                bool layGiaBia = (loaiLoi == "Theo Giá bìa") ||
                                 (mucPhat == 0) ||
                                 (tenLoi.Contains("hư")) ||
                                 (tenLoi.Contains("mất")) ||
                                 (tenLoi.Contains("giá bìa"));

                if (layGiaBia)
                {
                    if (_giaSachHienTai > 0)
                    {
                        txtSoTien.Text = _giaSachHienTai.ToString("N0");
                    }
                    else
                    {
                        txtSoTien.Text = "0";
                        if (!string.IsNullOrEmpty(txtTenSach.Text))
                        {
                            MessageBox.Show("Không tìm thấy giá nhập của sách này. Vui lòng nhập tiền phạt thủ công.", "Thông tin");
                            txtSoTien.Enabled = true;
                            txtSoTien.Focus();
                        }
                    }
                }
                else
                {
                    txtSoTien.Text = mucPhat.ToString("N0");
                    txtSoTien.Enabled = false;
                }
            }
        }

        private void btnTimPhieu_Click(object sender, EventArgs e)
        {
            using (FrmChonPhieu frm = new FrmChonPhieu())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ResetForm();

                    _dangLoadDuLieu = true;

                    txtMaPM.Text = frm.MaPM_Chon;
                    txtMaBS.Text = frm.MaBS_Chon;
                    txtmatt.Text = HomeForm.matt;

                    try
                    {
                        txtTenTT.Text = kn.ExecuteScalar1($"SELECT HoTenTT FROM ThuThu WHERE MaTT='{HomeForm.matt}'").ToString();
                        txtMaPP.Text = kn.ExecuteScalar1("EXEC sp_TaoMaPhieuPhat").ToString();
                    }
                    catch { }

                    dtpNgayTao.Value = DateTime.Now;
                    cboLoiViPham.Enabled = true;
                    dtpNgayTao.Enabled = true;
                    chkDaDongPhat.Enabled = true;

                    LayThongTinChiTiet(frm.MaPM_Chon, frm.MaBS_Chon);

                    _dangLoadDuLieu = false;
                }
            }
        }

        private void LayThongTinChiTiet(string maPM, string maBS)
        {
            try
            {
                SqlParameter[] p = { new SqlParameter("@MaPM", maPM), new SqlParameter("@MaBS", maBS) };
                DataTable dt = kn.ExecuteSPQuery("sp_GetThongTinGiaoDichPhat", p);

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtTenSach.Text = r["TenDS"].ToString();
                    txtBarcode.Text = r["Barcode"].ToString();
                    txtMaDG.Text = r["MaDG"].ToString();
                    txtTenDG.Text = r["HoTen"].ToString();

                    if (r["GiaSach"] != DBNull.Value)
                        _giaSachHienTai = Convert.ToDecimal(r["GiaSach"]);
                    else
                        _giaSachHienTai = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin: " + ex.Message);
            }
        }

        private void ResetForm()
        {
            _dangLoadDuLieu = true;
            txtMaPP.Clear();
            txtMaPM.Clear();
            txtMaBS.Clear();
            txtTenSach.Clear();
            txtBarcode.Clear();
            txtMaDG.Clear();
            txtTenDG.Clear();
            cboLoiViPham.SelectedIndex = -1;
            txtSoTien.Text = "0";
            chkDaDongPhat.Checked = false;
            _giaSachHienTai = 0;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            _dangLoadDuLieu = false;
        }

        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkLocNgay.Checked;
            dtpDenNgay.Enabled = chkLocNgay.Checked;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DateTime? tu = null;
            DateTime? den = null;
            if (chkLocNgay.Checked)
            {
                tu = dtpTuNgay.Value.Date;
                den = dtpDenNgay.Value.Date;
            }

            string kw = txtTuKhoa.Text.Trim();

            int tt = -1;
            if (cboTimTrangThai.SelectedValue != null)
                tt = (int)cboTimTrangThai.SelectedValue;

            TimKiem(tu, den, kw, tt);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            chkLocNgay.Checked = false;
            cboTimTrangThai.SelectedValue = -1;
            TimKiem(null, null, null, -1);
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("PHAT_THEM")) return;
            if (string.IsNullOrEmpty(txtMaPM.Text)) { MessageBox.Show("Chưa chọn phiếu mượn!"); return; }
            if (cboLoiViPham.SelectedIndex == -1) { MessageBox.Show("Chưa chọn lỗi!"); return; }

            try
            {
                Dictionary<string, object> param = new Dictionary<string, object>();
                param.Add("@MaPP", txtMaPP.Text);
                param.Add("@MaLoi", cboLoiViPham.SelectedValue.ToString());
                param.Add("@MaTT", txtmatt.Text);
                param.Add("@MaPM", txtMaPM.Text);
                param.Add("@MaBS", txtMaBS.Text);
                param.Add("@NgayTao", dtpNgayTao.Value);
                param.Add("@TrangThaiThanhToan", chkDaDongPhat.Checked);

                int kq = kn.ExecuteSPNonQuery("sp_ThemPhieuPhat", param);

                if (kq > 0)
                {
                    Logger.GhiNhatKy("INSERT", "PhieuPhat", txtMaPP.Text);
                    MessageBox.Show("Lập phiếu phạt thành công!");
                    ResetForm();
                    LoadDataGrid();
                    SetControlState_View();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("PHAT_SUA")) return;
            if (string.IsNullOrEmpty(txtMaPP.Text)) return;

            try
            {
                Dictionary<string, object> param = new Dictionary<string, object>();
                param.Add("@MaPP", txtMaPP.Text);
                param.Add("@MaLoi", cboLoiViPham.SelectedValue.ToString());
                param.Add("@NgayTao", dtpNgayTao.Value);
                param.Add("@TrangThaiThanhToan", chkDaDongPhat.Checked);

                kn.ExecuteSPNonQuery("sp_UpdatePhieuPhat", param);

                Logger.GhiNhatKy("UPDATE", "PhieuPhat", txtMaPP.Text);
                MessageBox.Show("Cập nhật thành công!");

                LoadDataGrid();
                SetControlState_View();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!HomeForm.CheckQuyen("PHAT_XOA")) return;
            if (string.IsNullOrEmpty(txtMaPP.Text)) return;

            string maPP = txtMaPP.Text;
            bool daThanhToan = chkDaDongPhat.Checked;

            string msg = $"Xóa phiếu phạt [{maPP}]?";
            if (daThanhToan) msg += "\n\n⚠ Cảnh báo: Phiếu này ĐÃ THU TIỀN! Xóa có thể ảnh hưởng đến doanh thu không chính xác";

            if (MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    Dictionary<string, object> param = new Dictionary<string, object>();
                    param.Add("@MaPP", maPP);

                    kn.ExecuteSPNonQuery("sp_DeletePhieuPhat", param);

                    Logger.GhiNhatKy("DELETE", "PhieuPhat", maPP);
                    MessageBox.Show("Xóa thành công!");

                    LoadDataGrid();
                    ResetForm();
                    SetControlState_View();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
    }
}