using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmQLKho : Form
    {
        // --- KHAI BÁO BIẾN ---
        KetNoi kn = new KetNoi();
        DataTable dtctnk = new DataTable();
        DataTable dtpnk = new DataTable();

        BindingSource bdsk = new BindingSource();
        BindingSource bdsctnk = new BindingSource();

        private bool isEditing = false; // Cờ xác định đang Sửa hay Thêm mới
        private bool isEditingDetail = false; // Cờ để biết đang sửa chi tiết

        public FrmQLKho()
        {
            InitializeComponent();
        }

        // --- PHẦN 1: CÁC HÀM HỖ TRỢ (HELPER METHODS) ---

        private void SetControlState(bool isEditingMode)
        {
            // Các nút chức năng chính
            btnnhapkho.Enabled = !isEditingMode;      // Nút Thêm
            btnsuaphieu.Enabled = !isEditingMode;     // Nút Sửa
            btnxoaphieunhap.Enabled = !isEditingMode; // Nút Xóa

            // Các nút thao tác Lưu/Hủy
            btnluu.Enabled = isEditingMode;
            btnhuy.Enabled = isEditingMode;

            // Khóa vùng tìm kiếm khi đang thêm/sửa để tránh xung đột
            grpTimKiem.Enabled = !isEditingMode;
            dgvphieunhap.Enabled = !isEditingMode;

            // Các ô nhập liệu Header
            cbbncc.Enabled = false;
            dtpngaynhap.Enabled = false;
            txtmapn.Enabled = false;
            txtmatt.Enabled = false;

            // Khu vực nhập sách chi tiết
            cbbds.Enabled = !isEditingMode;
            txtsl.Enabled = !isEditingMode;
            txtgiabia.Enabled = !isEditingMode;
            btnthemsachnhap.Enabled = !isEditingMode;
            cbbke.Enabled = !isEditingMode;
        }

        private void SetupBindingHeader()
        {
            txtmapn.DataBindings.Clear();
            cbbncc.DataBindings.Clear();
            txtmatt.DataBindings.Clear();
            dtpngaynhap.DataBindings.Clear();
            txttongsl.DataBindings.Clear();
            txttonggiatri.DataBindings.Clear();

            txtmapn.DataBindings.Add("Text", bdsk, "MaPN", true, DataSourceUpdateMode.Never);
            txtmatt.DataBindings.Add("Text", bdsk, "MaTT", true, DataSourceUpdateMode.Never);
            dtpngaynhap.DataBindings.Add("Value", bdsk, "NgayNhap", true, DataSourceUpdateMode.Never);

            txttongsl.DataBindings.Add("Text", bdsk, "TongSL", true, DataSourceUpdateMode.Never, "0", "#,##0");
            txttonggiatri.DataBindings.Add("Text", bdsk, "TongGiaTri", true, DataSourceUpdateMode.Never, "0", "#,##0");
            cbbncc.DataBindings.Add("SelectedValue", bdsk, "MaNCC", true, DataSourceUpdateMode.Never);
        }

        private void SetupBindingDetail()
        {
            cbbds.DataBindings.Clear();
            txtsl.DataBindings.Clear();
            txtgiabia.DataBindings.Clear();

            cbbds.DataBindings.Add("SelectedValue", bdsctnk, "MaDS", true, DataSourceUpdateMode.Never);
            txtsl.DataBindings.Add("Text", bdsctnk, "SLNhap", true, DataSourceUpdateMode.Never);
            txtgiabia.DataBindings.Add("Text", bdsctnk, "GiaNhap", true, DataSourceUpdateMode.Never, "0", "#,##0");
        }

        private void DoiTenCotPNK()
        {
            if (dgvphieunhap.Columns.Count > 0)
            {
                if (dgvphieunhap.Columns.Contains("MaPN")) dgvphieunhap.Columns["MaPN"].HeaderText = "Mã Phiếu";
                if (dgvphieunhap.Columns.Contains("MaTT")) dgvphieunhap.Columns["MaTT"].HeaderText = "Thủ Thư";
                if (dgvphieunhap.Columns.Contains("MaNCC")) dgvphieunhap.Columns["MaNCC"].HeaderText = "Nhà Cung Cấp";
                if (dgvphieunhap.Columns.Contains("NgayNhap")) dgvphieunhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                if (dgvphieunhap.Columns.Contains("TongSL")) dgvphieunhap.Columns["TongSL"].HeaderText = "Tổng SL";
                if (dgvphieunhap.Columns.Contains("TongGiaTri"))
                {
                    dgvphieunhap.Columns["TongGiaTri"].HeaderText = "Tổng Tiền";
                    dgvphieunhap.Columns["TongGiaTri"].DefaultCellStyle.Format = "#,##0";
                }
            }
        }

        private void DoiTenCotCTPN()
        {
            if (dgvchitiet.Columns.Count > 0)
            {
                if (dgvchitiet.Columns.Contains("MaDS")) dgvchitiet.Columns["MaDS"].HeaderText = "Mã Sách";
                if (dgvchitiet.Columns.Contains("TenDS")) dgvchitiet.Columns["TenDS"].HeaderText = "Tên Sách";
                if (dgvchitiet.Columns.Contains("SLNhap")) dgvchitiet.Columns["SLNhap"].HeaderText = "SL Nhập";
                if (dgvchitiet.Columns.Contains("GiaNhap"))
                {
                    dgvchitiet.Columns["GiaNhap"].HeaderText = "Giá Nhập";
                    dgvchitiet.Columns["GiaNhap"].DefaultCellStyle.Format = "#,##0";
                }
            }
        }

        private void LoadComboBoxKeSach()
        {
            DataTable dt = kn.ExcuteQuery1("SELECT MaKe, TenKe FROM KeSach");
            cbbke.DataSource = dt;
            cbbke.DisplayMember = "TenKe";
            cbbke.ValueMember = "MaKe";
            cbbke.SelectedIndex = -1;
        }

        private void LoadComboBoxNCC()
        {
            // Load cho form nhập liệu
            DataTable dtNCC = kn.ExcuteQuery1("SELECT MaNCC, TenNCC FROM NhaCungCap");
            cbbncc.DataSource = dtNCC;
            cbbncc.DisplayMember = "TenNCC";
            cbbncc.ValueMember = "MaNCC";
            cbbncc.SelectedIndex = -1;

            // Load cho form tìm kiếm (cần copy dt để tránh xung đột binding)
            DataTable dtNCCTim = dtNCC.Copy();
            cbbTimNCC.DataSource = dtNCCTim;
            cbbTimNCC.DisplayMember = "TenNCC";
            cbbTimNCC.ValueMember = "MaNCC";
            cbbTimNCC.SelectedIndex = -1;
        }

        private void LoadComboBoxSach()
        {
            DataTable dtSach = kn.ExcuteQuery1("SELECT MaDS, TenDS FROM DauSach");
            cbbds.DataSource = dtSach;
            cbbds.DisplayMember = "TenDS";
            cbbds.ValueMember = "MaDS";
            cbbds.SelectedIndex = -1;
        }

        private string SinhMaPhieuNhap()
        {
            string sql = "SELECT TOP 1 MaPN FROM PhieuNhapKho ORDER BY MaPN DESC";
            DataTable dt = kn.ExcuteQuery1(sql);
            string maMoi = "PN000001";

            if (dt.Rows.Count > 0)
            {
                string maCu = dt.Rows[0][0].ToString();
                string phanSo = maCu.Substring(2);
                int soMoi = int.Parse(phanSo) + 1;
                maMoi = "PN" + soMoi.ToString("D6");
            }
            return maMoi;
        }

        private void ResetDetailState()
        {
            isEditingDetail = false;
            cbbds.Enabled = true;
            txtsl.Enabled = true;
            txtgiabia.Enabled = true;
            cbbke.Enabled = true;

            cbbke.Visible = false;
            lbke.Visible = false;

            btnluuchitiet.Visible = false;
            btnthemsachnhap.Enabled = true;
            btnsuachitietpn.Enabled = true;

            cbbds.SelectedIndex = -1;
            txtsl.Text = "";
            txtgiabia.Text = "";
        }

        // --- PHẦN 2: TẢI DỮ LIỆU ---

        private void LoadDataPhieuNhap()
        {
            // Mặc định load tất cả (gọi SP Tìm kiếm với tham số null hết)
            TimKiem(null, null, null, null, null);
        }

        private void TimKiem(string maNCC, DateTime? tuNgay, DateTime? denNgay, decimal? giaTu, decimal? giaDen)
        {
            try
            {
                SqlParameter[] p = new SqlParameter[]
         {
            new SqlParameter("@MaNCC", maNCC == null ? (object)DBNull.Value : maNCC),
            new SqlParameter("@TuNgay", tuNgay == null ? (object)DBNull.Value : tuNgay),
            new SqlParameter("@DenNgay", denNgay == null ? (object)DBNull.Value : denNgay),
            new SqlParameter("@GiaTu", giaTu == null ? (object)DBNull.Value : giaTu),
            new SqlParameter("@GiaDen", giaDen == null ? (object)DBNull.Value : giaDen)
          };

                dtpnk = kn.ExecuteSPQuery("sp_TimKiemPhieuNhap", p);

                bdsk.DataSource = dtpnk;
                dgvphieunhap.DataSource = bdsk;

                DoiTenCotPNK();
                SetupBindingHeader();

                // Nếu không có dữ liệu tìm thấy, xóa lưới chi tiết
                if (dtpnk.Rows.Count == 0)
                {
                    dtctnk.Clear();
                    bdsctnk.DataSource = dtctnk;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void LoadDataChiTiet(string maPN)
        {
            try
            {
                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@MaPN", maPN) };
                dtctnk = kn.ExecuteSPQuery("sp_getchitietphieunhap", p);

                bdsctnk.DataSource = dtctnk;
                dgvchitiet.DataSource = bdsctnk;

                DoiTenCotCTPN();
                SetupBindingDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }

        // --- PHẦN 3: SỰ KIỆN FORM & GRID ---

        private void FrmQLKho_Load(object sender, EventArgs e)
        {
            if (HomeForm.CheckQuyen("KHO_XEM") == false)
            {
                this.Close();
                return;
            }

            // 2. Ẩn/Hiện nút theo quyền
            // Nếu không có quyền thêm -> Ẩn nút Thêm Header
            if (HomeForm.CheckQuyen("KHO_THEM") == false)
            {
                btnnhapkho.Visible = false;
                btnthemsachnhap.Visible = false; // Nút thêm chi tiết
            }

            // Nếu không có quyền Sửa -> Ẩn nút Sửa Header & Detail
            if (HomeForm.CheckQuyen("KHO_SUA") == false)
            {
                btnsuaphieu.Visible = false;
                btnsuachitietpn.Visible = false;
            }

            // Nếu không có quyền Xóa -> Ẩn nút Xóa Header & Detail
            if (HomeForm.CheckQuyen("KHO_XOA") == false)
            {
                btnxoaphieunhap.Visible = false;
                btnxoachitietpn.Visible = false;
            }

            dtpngaynhap.MaxDate = DateTime.Now;
            dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Today;

            LoadComboBoxNCC();
            LoadComboBoxSach();
            LoadComboBoxKeSach();

            LoadDataPhieuNhap();
            SetControlState(false);

            dgvphieunhap.SelectionChanged += Dgvphieunhap_SelectionChanged;
            dgvphieunhap.DataError += dgvphieunhap_DataError;
            dgvchitiet.DataError += dgvchitiet_DataError;
        }

        private void dgvchitiet_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void dgvphieunhap_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void Dgvphieunhap_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvphieunhap.CurrentRow == null || dgvphieunhap.Rows.Count == 0 || dgvphieunhap.CurrentRow.Index < 0)
                {
                    dtctnk.Clear();
                    bdsctnk.DataSource = dtctnk;
                    dgvchitiet.DataSource = bdsctnk;

                    txtsl.Clear();
                    txtgiabia.Clear();
                    cbbds.SelectedIndex = -1;
                    return;
                }

                var cellValue = dgvphieunhap.CurrentRow.Cells["MaPN"].Value;
                if (cellValue != null && !string.IsNullOrEmpty(cellValue.ToString()))
                {
                    string maPN = cellValue.ToString();
                    LoadDataChiTiet(maPN);
                }
            }
            catch
            {
            }
        }

        private void SelectRowByMaPN(string maPN)
        {
            try
            {
                dgvphieunhap.ClearSelection();
                foreach (DataGridViewRow row in dgvphieunhap.Rows)
                {
                    if (row.Cells["MaPN"].Value != null && row.Cells["MaPN"].Value.ToString() == maPN)
                    {
                        row.Selected = true;
                        dgvphieunhap.CurrentCell = row.Cells[0];
                        dgvphieunhap.FirstDisplayedScrollingRowIndex = row.Index;
                        LoadDataChiTiet(maPN);
                        return;
                    }
                }
            }
            catch { }
        }

        // --- PHẦN 4: LOGIC TÌM KIẾM & LỌC (CẬP NHẬT) ---

        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpTuNgay.Enabled = chkLocNgay.Checked;
            dtpDenNgay.Enabled = chkLocNgay.Checked;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // 1. Lấy mã NCC
            string maNCC = null;
            if (cbbTimNCC.SelectedIndex != -1)
            {
                maNCC = cbbTimNCC.SelectedValue.ToString();
            }

            // 2. Lấy Ngày
            DateTime? tuNgay = null;
            DateTime? denNgay = null;
            if (chkLocNgay.Checked)
            {
                tuNgay = dtpTuNgay.Value;
                denNgay = dtpDenNgay.Value;
            }

            // 3. Lấy Giá (cần tryparse để tránh lỗi nhập chữ)
            decimal? giaTu = null;
            decimal? giaDen = null;

            if (!string.IsNullOrEmpty(txtGiaTu.Text))
            {
                decimal val;
                if (decimal.TryParse(txtGiaTu.Text, out val)) giaTu = val;
                else { MessageBox.Show("Giá từ phải là số!"); return; }
            }

            if (!string.IsNullOrEmpty(txtGiaDen.Text))
            {
                decimal val;
                if (decimal.TryParse(txtGiaDen.Text, out val)) giaDen = val;
                else { MessageBox.Show("Giá đến phải là số!"); return; }
            }

            // GỌI HÀM TÌM KIẾM
            TimKiem(maNCC, tuNgay, denNgay, giaTu, giaDen);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Reset controls
            cbbTimNCC.SelectedIndex = -1;
            chkLocNgay.Checked = false;
            txtGiaTu.Clear();
            txtGiaDen.Clear();

            // Load lại toàn bộ (truyền null hết)
            LoadDataPhieuNhap();
        }

        // --- PHẦN 5: CÁC NÚT CHỨC NĂNG (CRUD) ---

        private void btnnhapkho_Click(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("KHO_THEM")) return;
            isEditing = false;
            SetControlState(true);

            txtmapn.DataBindings.Clear();
            cbbncc.DataBindings.Clear();
            txtmatt.DataBindings.Clear();
            dtpngaynhap.DataBindings.Clear();
            txttongsl.DataBindings.Clear();
            txttonggiatri.DataBindings.Clear();

            cbbds.DataBindings.Clear();
            txtsl.DataBindings.Clear();
            txtgiabia.DataBindings.Clear();

            txtmapn.Text = SinhMaPhieuNhap();
            txtmatt.Text = HomeForm.matt;
            dtpngaynhap.Value = DateTime.Today;
            cbbncc.SelectedIndex = -1;

            txttongsl.Text = "0";
            txttonggiatri.Text = "0";

            txtsl.Text = "";
            txtgiabia.Text = "";
            cbbds.SelectedIndex = -1;

            bdsctnk.DataSource = null;
            dgvchitiet.DataSource = null;

            btnhoanthanhthem.Visible = true;
            btnthemsachnhap.Visible = true;

            cbbncc.Enabled = true;
            dtpngaynhap.Enabled = true;
            cbbncc.Focus();
        }

        private void btnsuaphieu_Click(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("KHO_SUA")) return;
            if (string.IsNullOrEmpty(txtmapn.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isEditing = true;
            SetControlState(true);

            cbbncc.Enabled = true;
            dtpngaynhap.Enabled = true;
            cbbncc.Focus();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmapn.Text)) return;

            if (cbbncc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbncc.Focus();
                return;
            }

            try
            {
                if (isEditing) // SỬA
                {
                    Dictionary<string, object> paramUpdate = new Dictionary<string, object>();
                    paramUpdate.Add("@MaPN", txtmapn.Text.Trim());
                    paramUpdate.Add("@MaNCC", cbbncc.SelectedValue.ToString());
                    paramUpdate.Add("@NgayNhap", dtpngaynhap.Value);

                    kn.ExecuteSPNonQuery("sp_UpdatePhieuNhapKho", paramUpdate);

                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Logger.GhiNhatKy("UPDATE", "PhieuNhapKho", txtmapn.Text.Trim());

                    isEditing = false;
                    SetControlState(false);
                    LoadDataPhieuNhap();
                    SelectRowByMaPN(txtmapn.Text);
                }
                else // THÊM MỚI
                {
                    if (string.IsNullOrEmpty(txtmatt.Text))
                    {
                        MessageBox.Show("Thiếu thông tin thủ thư!", "Lỗi"); return;
                    }

                    Dictionary<string, object> p = new Dictionary<string, object>();
                    p.Add("@MaPN", txtmapn.Text.Trim());
                    p.Add("@MaTT", txtmatt.Text.Trim());
                    p.Add("@MaNCC", cbbncc.SelectedValue.ToString());
                    p.Add("@NgayNhap", dtpngaynhap.Value);

                    int kq = kn.ExecuteSPNonQuery("sp_themphieunhap", p);

                    if (kq > 0)
                    {
                        MessageBox.Show("Tạo phiếu thành công! Hãy nhập sách vào phiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadDataPhieuNhap();
                        Logger.GhiNhatKy("INSERT", "PhieuNhapKho", txtmapn.Text.Trim());
                        SelectRowByMaPN(txtmapn.Text);

                        cbbncc.Enabled = false;
                        dtpngaynhap.Enabled = false;
                        btnluu.Enabled = false;
                        btnhuy.Enabled = true;

                        cbbds.Enabled = true;
                        txtsl.Enabled = true;
                        txtgiabia.Enabled = true;
                        btnthemsachnhap.Enabled = true;

                        cbbke.Visible = true;
                        cbbke.Enabled = true;
                        lbke.Visible = true;

                        cbbds.Focus();
                        LoadDataChiTiet(txtmapn.Text);
                    }
                    else
                    {
                        MessageBox.Show("Lưu thất bại! Mã phiếu có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            isEditing = false;
            SetControlState(false);

            if (dgvphieunhap.CurrentRow != null && dgvphieunhap.CurrentRow.Index >= 0)
            {
                SetupBindingHeader();
                bdsk.ResetCurrentItem();
            }
            else
            {
                txtmapn.Clear();
                txtmatt.Clear();
                cbbncc.SelectedIndex = -1;
            }
        }

        private void btnxoaphieunhap_Click(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("KHO_XOA")) return;
            if (string.IsNullOrEmpty(txtmapn.Text)) return;
            
            string maPN = txtmapn.Text;
            if (MessageBox.Show($"Xóa phiếu [{maPN}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bdsk.SuspendBinding();

                    Dictionary<string, object> param = new Dictionary<string, object>();
                    param.Add("@MaPN", maPN);

                    kn.ExecuteSPNonQuery("sp_XoaPhieuNhapRong", param);

                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    Logger.GhiNhatKy("DELETE", "PhieuNhapKho", maPN);

                    LoadDataPhieuNhap();

                    if (bdsk.Count == 0)
                    {
                        txtmapn.Clear();
                        txtmatt.Clear();
                        cbbncc.SelectedIndex = -1;
                        bdsctnk.DataSource = null;
                        dgvchitiet.DataSource = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    bdsk.ResumeBinding();
                }
            }
        }

        private void btnthemsachnhap_Click(object sender, EventArgs e)
        {
            if (cbbds.SelectedIndex == -1) { MessageBox.Show("Chọn sách!"); return; }
            if (cbbke.SelectedIndex == -1) { MessageBox.Show("Chọn kệ!"); return; }
            if (string.IsNullOrEmpty(txtsl.Text) || int.Parse(txtsl.Text) <= 0) { MessageBox.Show("Số lượng > 0!"); return; }
            if (string.IsNullOrEmpty(txtgiabia.Text)) { MessageBox.Show("Nhập giá!"); return; }

            string maDSChon = cbbds.SelectedValue.ToString();

            foreach (DataRow row in dtctnk.Rows)
            {
                if (row["MaDS"].ToString() == maDSChon)
                {
                    MessageBox.Show($"Sách [{maDSChon}] đã có trong phiếu nhập này rồi!", "Trùng lặp sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            try
            {
                Dictionary<string, object> p = new Dictionary<string, object>
                {
                    { "@MaPN", txtmapn.Text },
                    { "@MaDS", cbbds.SelectedValue.ToString() },
                    { "@MaKe", cbbke.SelectedValue.ToString() },
                    { "@SLNhap", int.Parse(txtsl.Text) },
                    { "@GiaNhap", decimal.Parse(txtgiabia.Text) }
                };

                kn.ExecuteSPNonQuery("sp_themchitiet_va_bansao", p);

                MessageBox.Show("Thêm sách thành công!");
                string maSach = cbbds.SelectedValue.ToString();
                string logInfo = $"{txtmapn.Text}|{maSach}";

                Logger.GhiNhatKy("INSERT_DETAIL", "ChiTietNhapKho", logInfo);
                LoadDataChiTiet(txtmapn.Text);
                LoadDataPhieuNhap();

                cbbds.SelectedIndex = -1;
                txtsl.Text = "";
                txtgiabia.Text = "";
                cbbds.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sách: " + ex.Message);
            }
        }

        private void btnthemsachmoi_Click(object sender, EventArgs e)
        {
            FrmThemDS frm = new FrmThemDS();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadComboBoxSach();
                try { cbbds.SelectedValue = frm.MaSachMoi; } catch { }
                MessageBox.Show("Đã cập nhật sách mới: " + frm.MaSachMoi);
            }
        }

        private void btnsuachitietpn_Click(object sender, EventArgs e)
        {
            if (dgvchitiet.CurrentRow == null || dgvchitiet.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo");
                return;
            }

            isEditingDetail = true;
            cbbds.Enabled = false;
            txtsl.Enabled = false;
            txtgiabia.Enabled = true;
            cbbke.Enabled = false;

            btnluuchitiet.Visible = true;
            btnthemsachnhap.Enabled = false;
            btnsuachitietpn.Enabled = false;

            txtgiabia.Focus();
            MessageBox.Show("Chế độ Sửa: Bạn chỉ có thể cập nhật GIÁ NHẬP cho lô sách này.", "Thông báo");
        }

        private void btnluuchitiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtgiabia.Text)) { MessageBox.Show("Giá nhập không được để trống!"); return; }

            try
            {
                string maPN = txtmapn.Text;
                string maDS = cbbds.SelectedValue.ToString();
                decimal giaMoi = decimal.Parse(txtgiabia.Text);

                Dictionary<string, object> p = new Dictionary<string, object>();
                p.Add("@MaPN", maPN);
                p.Add("@MaDS", maDS);
                p.Add("@GiaNhapMoi", giaMoi);

                kn.ExecuteSPNonQuery("sp_UpdateChiTietNhapKho_PriceOnly", p);

                MessageBox.Show("Cập nhật giá thành công!", "Thông báo");
                string logInfo = $"{maPN}|{maDS}";

                Logger.GhiNhatKy("UPDATE_DETAIL", "ChiTietNhapKho", logInfo);
                ResetDetailState();
                LoadDataChiTiet(maPN);
                LoadDataPhieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnhoanthanhthem_Click(object sender, EventArgs e)
        {
            btnhuy_Click(sender, e);
            btnhoanthanhthem.Visible = false;
            btnthemsachnhap.Visible = false;
            lbke.Visible = false;
            cbbke.Visible = false;
            MessageBox.Show("Đã hoàn tất quá trình nhập phiếu!", "Thông báo");
        }

        private void btnxoachitietpn_Click(object sender, EventArgs e)
        {
            if (dgvchitiet.CurrentRow == null || dgvchitiet.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng sách muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPN = txtmapn.Text;
            string maDS = dgvchitiet.CurrentRow.Cells["MaDS"].Value.ToString();
            string tenSach = dgvchitiet.CurrentRow.Cells["TenDS"].Value.ToString();

            DialogResult dr = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sách [{tenSach}] khỏi phiếu nhập này?\n\nLƯU Ý: Tất cả các bản sao (Barcode) của sách này trong kho cũng sẽ bị xóa theo!",
                "Cảnh báo xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    Dictionary<string, object> p = new Dictionary<string, object>();
                    p.Add("@MaPN", maPN);
                    p.Add("@MaDS", maDS);

                    kn.ExecuteSPNonQuery("sp_DeleteChiTietNhapKho", p);

                    MessageBox.Show("Đã xóa sách và các bản sao liên quan thành công!", "Thông báo");
                    string logInfo = $"{maPN}|{maDS}";
                    Logger.GhiNhatKy("DELETE_DETAIL", "ChiTietNhapKho", logInfo);

                    LoadDataChiTiet(maPN);
                    LoadDataPhieuNhap();

                    cbbds.SelectedIndex = -1;
                    txtsl.Text = "";
                    txtgiabia.Text = "";
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Lỗi xóa: " + sqlEx.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message);
                }
            }
        }

        private void grpHeader_Enter(object sender, EventArgs e) { }
        private void lbke_Click(object sender, EventArgs e) { }
        private void grpDetail_Enter(object sender, EventArgs e) { }
    }
}