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
using System.Text.RegularExpressions;

namespace QuanLyThuVien_CT
{
    public partial class FrmDocGia : Form
    {
        public FrmDocGia()
        {
            InitializeComponent();
        }
        KetNoi kn = new KetNoi();
        DataTable dt = new DataTable();
        BindingSource bds = new BindingSource();

        private bool isUpdating = false;
        private bool isAdding = false;

        private void InitCombos()
        {
            // 1. Loại độc giả
            DataTable dtLoai = kn.ExcuteQuery1("SELECT MaLoaiDG, TenLoaiDG FROM LoaiDG");
            cbbloaidg.DataSource = dtLoai;
            cbbloaidg.DisplayMember = "TenLoaiDG";
            cbbloaidg.ValueMember = "MaLoaiDG";
            cbbloaidg.DropDownStyle = ComboBoxStyle.DropDownList;

            // 2. Trạng thái hoạt động (1/0)
            DataTable dtTrangThai = new DataTable();
            dtTrangThai.Columns.Add("Value", typeof(int));
            dtTrangThai.Columns.Add("Text", typeof(string));
            dtTrangThai.Rows.Add(1, "Đang hoạt động");
            dtTrangThai.Rows.Add(0, " Đã ngưng hoạt động");
            cbbtthd.DataSource = dtTrangThai;
            cbbtthd.DisplayMember = "Text";
            cbbtthd.ValueMember = "Value";

            // 3. Khoa (cho sinh viên)
            DataTable dtKhoa = kn.ExcuteQuery1("SELECT MaKhoa, TenKhoa FROM Khoa");
            cbbkhoa.DataSource = dtKhoa;
            cbbkhoa.DisplayMember = "TenKhoa";
            cbbkhoa.ValueMember = "MaKhoa";
            cbbkhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            // 4. Khoa (cho giảng viên) – dùng lại nguồn, clone ra cho an toàn
            cbbkhoagv.DataSource = dtKhoa.Copy();
            cbbkhoagv.DisplayMember = "TenKhoa";
            cbbkhoagv.ValueMember = "MaKhoa";
            cbbkhoagv.DropDownStyle = ComboBoxStyle.DropDownList;

            // 5. Niên khóa (ví dụ, bạn có thể chỉnh danh sách)
            var nienKhoaList = new[]
            {
            "2018-2022", "2019-2023", "2020-2024", "2021-2025",
            "2022-2026", "2023-2027", "2024-2028", "2025-2029", "2026-2030"
             };
            cbbnienkhoa.DataSource = nienKhoaList;
            cbbnienkhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            // 6. Học hàm
            var hocHamList = new[] { "Thạc sĩ", "Tiến sĩ", "PGS. Tiến sĩ", "Giáo sư" };
            cbbhh.DataSource = hocHamList;
            cbbhh.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void DoiTenCot()
        {
            if (dgvdg.Columns.Count > 0)
            {
                dgvdg.Columns["MaDG"].HeaderText = "Mã ĐG";
                dgvdg.Columns["HoTen"].HeaderText = "Tên Độc giả";
                dgvdg.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvdg.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvdg.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvdg.Columns["sdt"].HeaderText = "SĐT";
                dgvdg.Columns["Email"].HeaderText = "Email";
                dgvdg.Columns["HSD"].HeaderText = "Hạn sử dụng";
                dgvdg.Columns["TrangThaiHoatDong"].HeaderText = "Trạng thái";
                dgvdg.Columns["TenLoaiDG"].HeaderText = "Loại Độc giả";
                dgvdg.Columns["TenKhoa"].HeaderText = "Khoa";

                // --- 2. CÁC CỘT ẨN KHỎI DATAGRIDVIEW ---
                string[] colsToHide = { "MaLoaiDG", "MaKhoa", "HSD", "Email", "Lop", "NienKhoa", "HocHam", "NamLV" };
                foreach (string col in colsToHide)
                {
                    if (dgvdg.Columns.Contains(col)) dgvdg.Columns[col].Visible = false;
                }
            }
        }

        void DieuHuongDuLieu()
        {
            txtmadg.DataBindings.Clear();
            txtten.DataBindings.Clear();
            txtdiachi.DataBindings.Clear();
            txtsdt.DataBindings.Clear();
            txtemail.DataBindings.Clear();
            dtpns.DataBindings.Clear();
            dtphsd.DataBindings.Clear();
            cbbloaidg.DataBindings.Clear();
            cbbtthd.DataBindings.Clear();
            rdgtnam.DataBindings.Clear();
            rdgtnu.DataBindings.Clear();
            cbbkhoa.DataBindings.Clear();
            cbbkhoagv.DataBindings.Clear();
            txtlop.DataBindings.Clear();
            cbbnienkhoa.DataBindings.Clear();
            cbbhh.DataBindings.Clear();
            dtnlv.DataBindings.Clear();

            txtmadg.DataBindings.Add("Text", bds, "MaDG", true, DataSourceUpdateMode.Never);
            txtten.DataBindings.Add("Text", bds, "HoTen", true, DataSourceUpdateMode.Never);
            txtdiachi.DataBindings.Add("Text", bds, "DiaChi", true, DataSourceUpdateMode.Never);
            txtsdt.DataBindings.Add("Text", bds, "sdt", true, DataSourceUpdateMode.Never);
            txtemail.DataBindings.Add("Text", bds, "Email", true, DataSourceUpdateMode.Never);

            Binding bNgaySinh = new Binding("Value", bds, "NgaySinh", true, DataSourceUpdateMode.OnPropertyChanged);
            bNgaySinh.Format += (s, e) => { if (e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString())) e.Value = DateTime.Today; };
            dtpns.DataBindings.Add(bNgaySinh);

            Binding bHSD = new Binding("Value", bds, "HSD", true, DataSourceUpdateMode.OnPropertyChanged);
            bHSD.Format += (s, e) => { if (e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString())) e.Value = DateTime.Today; };
            dtphsd.DataBindings.Add(bHSD);

            cbbloaidg.DataBindings.Add("SelectedValue", bds, "MaLoaiDG", true, DataSourceUpdateMode.Never);
            cbbtthd.DataBindings.Add("SelectedValue", bds, "TrangThaiHoatDong", true, DataSourceUpdateMode.Never);

            cbbkhoa.DataBindings.Add("SelectedValue", bds, "MaKhoa", true, DataSourceUpdateMode.Never);
            txtlop.DataBindings.Add("Text", bds, "Lop", true, DataSourceUpdateMode.Never);
            cbbnienkhoa.DataBindings.Add("Text", bds, "NienKhoa", true, DataSourceUpdateMode.Never);

            cbbkhoagv.DataBindings.Add("SelectedValue", bds, "MaKhoa", true, DataSourceUpdateMode.Never);
            cbbhh.DataBindings.Add("Text", bds, "HocHam", true, DataSourceUpdateMode.Never);

            Binding bNamLV = new Binding("Value", bds, "NamLV", true, DataSourceUpdateMode.OnPropertyChanged);
            bNamLV.Format += (s, e) => { if (e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString())) e.Value = DateTime.Today; };
            dtnlv.DataBindings.Add(bNamLV);

            bds.CurrentItemChanged -= Bds_CurrentItemChanged;
            bds.CurrentItemChanged += Bds_CurrentItemChanged;
        }

        private void Bds_CurrentItemChanged(object sender, EventArgs e)
        {
            if (bds.Current != null && !(bds.Current is DataRowView) && bds.Current is ICustomTypeDescriptor)
                return;

            if (bds.Current != null)
            {
                DataRowView currentRow = (DataRowView)bds.Current;

                string gioiTinh = currentRow["GioiTinh"] != DBNull.Value ? currentRow["GioiTinh"].ToString() : "";
                rdgtnam.Checked = gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase);
                rdgtnu.Checked = gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase);

                string maLoaiDG = currentRow["MaLoaiDG"] != DBNull.Value ? currentRow["MaLoaiDG"].ToString() : "";

                if (maLoaiDG.StartsWith("L01"))
                {
                    pnlsv.Visible = true;
                    pnlgv.Visible = false;
                }
                else if (maLoaiDG.StartsWith("L02"))
                {
                    pnlsv.Visible = false;
                    pnlgv.Visible = true;
                }
                else
                {
                    pnlsv.Visible = false;
                    pnlgv.Visible = false;
                }
            }
            else
            {
                pnlsv.Visible = false;
                pnlgv.Visible = false;
            }
        }

        private void CbbLoaiDG_Changed(object sender, EventArgs e)
        {
            if (cbbloaidg.SelectedItem == null)
            {
                pnlsv.Visible = false;
                pnlgv.Visible = false;
                return;
            }

            string loai = cbbloaidg.Text.Trim().ToLower();

            if (loai.Contains("sinh viên"))
            {
                pnlsv.Visible = true;
                pnlgv.Visible = false;
            }
            else if (loai.Contains("giảng viên"))
            {
                pnlsv.Visible = false;
                pnlgv.Visible = true;
            }
            else
            {
                pnlsv.Visible = false;
                pnlgv.Visible = false;
            }
        }

        void loaddata()
        {
            string dg = @"sp_getdocgia";
            dt = kn.ExecuteSPQuery(dg, null);
            bds.DataSource = dt;
            dgvdg.DataSource = bds;
            dgvdg.AutoResizeColumns();
            DieuHuongDuLieu();
            DoiTenCot();
        }

        private void SetControlState(bool isEditing)
        {
            // 1. Kiểm soát các nút chức năng
            btnthem.Enabled = !isEditing;
            btnsua.Enabled = !isEditing;
            btnxoa.Enabled = !isEditing;

            btnluu.Visible = isEditing;
            btnhuy.Visible = isEditing;

            // 2. Kiểm soát DataGridView
            dgvdg.Enabled = !isEditing;

            // 3. Kiểm soát các Controls nhập liệu (Sửa lại Logic ReadOnly/Enabled)

            // Mã DG: Luôn ReadOnly (Không bao giờ cho sửa trực tiếp)
            txtmadg.ReadOnly = true;

            // Các ô nhập liệu khác: ReadOnly khi KHÔNG SỬA, Bỏ ReadOnly khi SỬA
            txtten.ReadOnly = !isEditing;
            txtdiachi.ReadOnly = !isEditing;
            txtsdt.ReadOnly = !isEditing;
            txtemail.ReadOnly = !isEditing;

            // Các control đặc biệt (DateTimePicker, ComboBox, RadioButton, Panel): Dùng Enabled
            dtpns.Enabled = isEditing;
            dtphsd.Enabled = isEditing;
            cbbloaidg.Enabled = isEditing;
            cbbtthd.Enabled = isEditing;
            rdgtnam.Enabled = isEditing;
            rdgtnu.Enabled = isEditing;

            pnlsv.Enabled = isEditing;
            pnlgv.Enabled = isEditing;

            if (!isEditing)
            {
                isAdding = false;
                isUpdating = false;
            }
        }
         private ErrorProvider errorProvider1 = new ErrorProvider(); 

        // --- HÀM VALIDATE CHUNG (Visual Feedback) ---
        private void ShowError(Control control, string message)
        {
            control.BackColor = Color.MistyRose;
            errorProvider1.SetError(control, message);
        }

        private void ClearError(Control control)
        {
            control.BackColor = Color.White;
            errorProvider1.SetError(control, "");
        }

        // --- CÁC SỰ KIỆN VALIDATE ---

        // 1. Số điện thoại
        private void txtsdt_Leave(object sender, EventArgs e)
        {
            string sdt = txtsdt.Text.Trim();
            if (string.IsNullOrEmpty(sdt)) return;

            if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                ShowError(txtsdt, "SĐT phải có 10 chữ số và bắt đầu bằng số 0.");
            }
            else
            {
                ClearError(txtsdt);
            }
        }
        private void txtsdt_TextChanged_Validate(object sender, EventArgs e)
        {
            ClearError(txtsdt);
        }

        // 2. Email (Có thể không bắt buộc đuôi @ufm.edu.vn đối với Độc giả vãng lai, nhưng cần đúng định dạng Email)
        // Nếu bạn muốn bắt buộc đuôi ufm thì sửa lại regex giống form Thủ thư
        private void txtemail_Leave(object sender, EventArgs e)
        {
            string email = txtemail.Text.Trim();
            if (string.IsNullOrEmpty(email)) return;

            // Regex email cơ bản hoặc kiểm tra đuôi nếu muốn
            // Ví dụ: Bắt buộc @ufm.edu.vn cho sinh viên/giảng viên
            if (!email.ToLower().EndsWith("@ufm.edu.vn"))
            {
                ShowError(txtemail, "Email độc giả phải thuộc tên miền @ufm.edu.vn");
            }
            else
            {
                ClearError(txtemail);
            }
        }
        private void txtemail_TextChanged_Validate(object sender, EventArgs e)
        {
            ClearError(txtemail);
        }

        // 3. Ngày sinh (Độc giả thường phải >= 18 tuổi)
        private void dtpns_ValueChanged_Validate(object sender, EventArgs e)
        {
            DateTime birthDate = dtpns.Value;
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                errorProvider1.SetError(dtpns, $"Độc giả chưa đủ 18 tuổi! (Hiện tại: {age})");
            }
            else
            {
                errorProvider1.SetError(dtpns, "");
            }
        }
        private void FrmDocGia_Load(object sender, EventArgs e)
        {
            // --- PHÂN QUYỀN: XEM ---
            if (HomeForm.CheckQuyen("DG_XEM") == false)
            {
                this.Close();
                return;
            }

            InitCombos();
            SetControlState(false);
            pnlsv.Visible = false;
            pnlgv.Visible = true;

            loaddata();

            dtpns.Format = DateTimePickerFormat.Custom;
            dtpns.CustomFormat = "dd/MM/yyyy";
            dtpns.MaxDate = DateTime.Today;

            dtphsd.Format = DateTimePickerFormat.Custom;
            dtphsd.CustomFormat = "dd/MM/yyyy";

            dtnlv.Format = DateTimePickerFormat.Custom;
            dtnlv.CustomFormat = "dd/MM/yyyy";

            // --- PHÂN QUYỀN: THÊM/SỬA/XÓA ---
            if (HomeForm.CheckQuyen("DG_THEM") == false) btnthem.Visible = false;
            if (HomeForm.CheckQuyen("DG_SUA") == false) btnsua.Visible = false;
            if (HomeForm.CheckQuyen("DG_XOA") == false) btnxoa.Visible = false;

            txtsdt.Leave += txtsdt_Leave;
            txtsdt.TextChanged += txtsdt_TextChanged_Validate;

            txtemail.Leave += txtemail_Leave;
            txtemail.TextChanged += txtemail_TextChanged_Validate;

            dtpns.ValueChanged += dtpns_ValueChanged_Validate;
        }

        public DateTime hsd;
        public string hsdformat;
        public DateTime ngaySinh;
        public string nsformat;

        private string TaoMaDongGia(string prefix)
        {
            string sql = $"SELECT TOP 1 MaDG FROM DocGia WHERE MaDG LIKE '{prefix}%' ORDER BY MaDG DESC";
            DataTable dtMa = kn.ExcuteQuery1(sql);

            string newMa = prefix + "000001";

            if (dtMa.Rows.Count > 0)
            {
                string last = dtMa.Rows[0]["MaDG"].ToString();
                int num = int.Parse(last.Substring(prefix.Length));
                num++;
                newMa = prefix + num.ToString("D6");
            }
            return newMa;
        }

        private void cbbloaidg_Changed(object sender, EventArgs e)
        {
            if (cbbloaidg.SelectedValue == null || cbbloaidg.SelectedValue is DataRowView)
                return;

            string loai = cbbloaidg.SelectedValue.ToString();

            if (loai == "L01")   // Sinh viên
            {
                pnlsv.Visible = true;
                pnlgv.Visible = false;
                txtmadg.Text = TaoMaDongGia("ST");
            }
            else if (loai == "L02") // Giảng viên
            {
                pnlsv.Visible = false;
                pnlgv.Visible = true;
                txtmadg.Text = TaoMaDongGia("LE");
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                isAdding = true;
                isUpdating = false;
                SetControlState(true);

                txtmadg.Clear();
                txtten.Clear();
                txtdiachi.Clear();
                txtsdt.Clear();
                txtemail.Clear();

                rdgtnam.Checked = false;
                rdgtnu.Checked = false;
                dtpns.Value = DateTime.Today;
                cbbtthd.SelectedValue = -1;

                cbbloaidg.SelectedIndex = -1;
                pnlsv.Visible = false;
                pnlgv.Visible = false;

                bds.AddNew();
                cbbloaidg.Focus();
                MessageBox.Show("Vui lòng chọn loại độc giả (Sinh viên / Giảng viên) để tạo mã tự động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuẩn bị thêm mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetControlState(false);
            }
        }

        private string GenerateNewMaDG(string prefix)
        {
            string sql = $"SELECT TOP 1 MaDG FROM DocGia WHERE MaDG LIKE '{prefix}%' ORDER BY MaDG DESC";
            DataTable dtMa = kn.ExcuteQuery1(sql);

            string newMaDG = $"{prefix}000001";

            if (dtMa != null && dtMa.Rows.Count > 0)
            {
                string lastMa = dtMa.Rows[0]["MaDG"].ToString();
                if (lastMa.Length > prefix.Length)
                {
                    string numPartString = lastMa.Substring(prefix.Length);
                    if (int.TryParse(numPartString, out int numPart))
                    {
                        numPart++;
                        newMaDG = prefix + numPart.ToString("D6");
                    }
                }
            }
            return newMaDG;
        }

        private void ValidateLopSV(object sender, EventArgs e)
        {
            if (txtlop.Text.Length != 6)
            {
                MessageBox.Show("Lớp sinh viên phải gồm đúng 6 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtlop.Focus();
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmadg.Text) || dgvdg.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataRowView currentRow = bds.Current as DataRowView;
            if (currentRow != null) currentRow.BeginEdit();

            isAdding = false;
            isUpdating = true;

            SetControlState(true);
            cbbloaidg.Enabled = !isUpdating;
            txtten.Focus();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string maDG = txtmadg.Text.Trim();
            if (string.IsNullOrWhiteSpace(maDG))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn XÓA CỨNG độc giả có mã {maDG} không? Thao tác này sẽ xóa toàn bộ lịch sử giao dịch liên quan và không thể phục hồi!",
                                                  "Xác nhận Xóa Cứng", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Dictionary<string, object> parameters = new Dictionary<string, object> { { "@MaDG", maDG } };
                    kn.ExecuteSPNonQuery("sp_HardDeleteDocGia", parameters);

                    // --- GHI LOG DELETE ---
                    Logger.GhiNhatKy("DELETE", "DocGia", maDG, $"Xóa độc giả: {maDG}");

                    MessageBox.Show("Xóa độc giả thành công! Dữ liệu đã được loại bỏ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi XÓA dữ liệu: " + ex.Message, "Lỗi Nghiệp vụ Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    loaddata();
                }
            }
        }

        private Dictionary<string, object> GetDocGiaParameters(string maLoaiDG)
        {
            string gioiTinh = rdgtnam.Checked ? "Nam" : (rdgtnu.Checked ? "Nữ" : null);
            int trangThaiHD = cbbtthd.SelectedValue != null ? Convert.ToInt32(cbbtthd.SelectedValue) : 1;

            var parameters = new Dictionary<string, object>
            {
                {"@MaDG", txtmadg.Text.Trim()},
                {"@HoTen", txtten.Text.Trim()},
                {"@NgaySinh", dtpns.Value.Date},
                {"@GioiTinh", gioiTinh ?? (object)DBNull.Value},
                {"@DiaChi", txtdiachi.Text.Trim()},
                {"@SDT", txtsdt.Text.Trim()},
                {"@Email", txtemail.Text.Trim()},
                {"@HSD", dtphsd.Value.Date},
                {"@TrangThaihd", trangThaiHD}
            };

            if (maLoaiDG == "L01") // Sinh viên
            {
                string maKhoaSV = cbbkhoa.SelectedValue?.ToString();
                parameters.Add("@MaKhoa", string.IsNullOrEmpty(maKhoaSV) ? (object)DBNull.Value : maKhoaSV);
                parameters.Add("@Lop", txtlop.Text.Trim());
                parameters.Add("@NienKhoa", cbbnienkhoa.Text);
            }
            else if (maLoaiDG == "L02") // Giảng viên
            {
                string maKhoaGV = cbbkhoagv.SelectedValue?.ToString();
                parameters.Add("@MaKhoa", string.IsNullOrEmpty(maKhoaGV) ? (object)DBNull.Value : maKhoaGV);
                string hocHam = cbbhh.Text;
                parameters.Add("@HocHam", string.IsNullOrEmpty(hocHam) ? (object)DBNull.Value : hocHam);
                parameters.Add("@NamLV", dtnlv.Value.Date);
            }

            return parameters;
        }

        private bool ValidateData()
        {
            string maLoaiDG = cbbloaidg.SelectedValue?.ToString();

            // 1. Kiểm tra rỗng chung
            if (string.IsNullOrWhiteSpace(txtten.Text) ||
                string.IsNullOrWhiteSpace(txtdiachi.Text) ||
                string.IsNullOrWhiteSpace(txtsdt.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text) ||
                maLoaiDG == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường thông tin bắt buộc.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 2. Kiểm tra SĐT (Regex)
            if (!Regex.IsMatch(txtsdt.Text.Trim(), @"^0\d{9}$"))
            {
                ShowError(txtsdt, "SĐT không hợp lệ.");
                MessageBox.Show("Số điện thoại không đúng định dạng (10 số, bắt đầu là 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsdt.Focus();
                return false;
            }

            // 3. Kiểm tra Email
            if (!txtemail.Text.Trim().ToLower().EndsWith("@ufm.edu.vn"))
            {
                ShowError(txtemail, "Email sai tên miền.");
                MessageBox.Show("Email phải có đuôi @ufm.edu.vn", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtemail.Focus();
                return false;
            }

            // 4. Kiểm tra Tuổi
            DateTime birthDate = dtpns.Value;
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                MessageBox.Show($"Độc giả phải đủ 18 tuổi. (Tuổi hiện tại: {age})", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpns.Focus();
                return false;
            }

            // 5. Kiểm tra Giới tính
            if (!rdgtnam.Checked && !rdgtnu.Checked)
            {
                MessageBox.Show("Vui lòng chọn Giới tính.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 6. Kiểm tra riêng từng loại
            if (maLoaiDG == "L01") // Sinh viên
            {
                if (cbbkhoa.SelectedValue == null || string.IsNullOrWhiteSpace(txtlop.Text) || cbbnienkhoa.Text == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin Sinh viên (Khoa, Lớp, Niên khóa).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (txtlop.Text.Length != 5)
                {
                    MessageBox.Show("Lớp sinh viên phải gồm đúng 5 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            else if (maLoaiDG == "L02") // Giảng viên
            {
                if (cbbkhoagv.SelectedValue == null || cbbhh.Text == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin Giảng viên (Khoa, Học hàm).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void btnluu_Click_1(object sender, EventArgs e)
        {
            if (!isAdding && !isUpdating)
            {
                MessageBox.Show("Vui lòng nhấn Thêm hoặc Sửa trước khi Lưu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateData()) return;

            bool saveSuccess = false;
            string actionType = isAdding ? "Thêm" : "Cập nhật";

            try
            {
                string maLoaiDG = cbbloaidg.SelectedValue?.ToString();
                string spName = isAdding ? (maLoaiDG == "L01" ? "sp_CreateDocGia_SinhVien" : "sp_CreateDocGia_GiangVien")
                                         : (maLoaiDG == "L01" ? "sp_UpdateDocGia_SinhVien" : "sp_UpdateDocGia_GiangVien");

                Dictionary<string, object> parameters = GetDocGiaParameters(maLoaiDG);
                kn.ExecuteSPNonQuery(spName, parameters);

                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null) currentRow.EndEdit();

                saveSuccess = true;
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 50001)
                    MessageBox.Show(sqlEx.Message, "Cảnh báo Nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Lỗi CSDL không xác định: " + sqlEx.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null) currentRow.CancelEdit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chương trình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null) currentRow.CancelEdit();
            }

            if (saveSuccess)
            {
                MessageBox.Show($"{actionType} độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // --- GHI LOG INSERT/UPDATE ---
                string hanhDong = isAdding ? "INSERT" : "UPDATE";
                string chiTiet = isAdding ? $"Thêm mới độc giả: {txtmadg.Text} - {txtten.Text}" : $"Cập nhật độc giả: {txtmadg.Text}";
                Logger.GhiNhatKy(hanhDong, "DocGia", txtmadg.Text, chiTiet);

                SetControlState(false);
                loaddata();
            }
        }

        private void cbbloaidg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isAdding || cbbloaidg.SelectedValue == null || cbbloaidg.SelectedValue is DataRowView)
                return;

            string maLoaiDG = cbbloaidg.SelectedValue.ToString();
            string newMaDG = "";
            dtphsd.Value = DateTime.Today.AddYears(7);

            if (maLoaiDG.StartsWith("L01"))
            {
                newMaDG = GenerateNewMaDG("ST");
                pnlsv.Visible = true;
                pnlgv.Visible = false;
            }
            else if (maLoaiDG.StartsWith("L02"))
            {
                newMaDG = GenerateNewMaDG("LE");
                pnlsv.Visible = false;
                pnlgv.Visible = true;
            }
            else
            {
                pnlsv.Visible = false;
                pnlgv.Visible = false;
            }

            txtmadg.Text = newMaDG;
            txtten.Focus();
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            if (isAdding || isUpdating)
            {
                bds.CancelEdit();
                SetControlState(false);
                loaddata();
            }
        }

        private void dtphsd_ValueChanged(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            bds.RemoveFilter();
            loaddata();
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtKeyword.Text.Trim();
                // Xử lý các ký tự đặc biệt trong Filter của DataView
                keyword = keyword.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]");

                if (string.IsNullOrEmpty(keyword))
                {
                    bds.RemoveFilter();
                    return;
                }

                // Xây dựng chuỗi lọc bao gồm tất cả các trường hiển thị
                // Lưu ý: Các trường số hoặc ngày tháng có thể cần convert nếu muốn tìm (ở đây giả định tìm text)
                string filterExpression = string.Format(
                    "MaDG LIKE '%{0}%' OR " +
                    "HoTen LIKE '%{0}%' OR " +
                    "sdt LIKE '%{0}%' OR " +
                    "Email LIKE '%{0}%' OR " +
                    "DiaChi LIKE '%{0}%' OR " +       // Thêm Địa chỉ
                    "GioiTinh LIKE '%{0}%' OR " +     // Thêm Giới tính
                    "TenLoaiDG LIKE '%{0}%' OR " +    // Thêm Tên Loại ĐG
                    "TenKhoa LIKE '%{0}%'",           // Thêm Tên Khoa
                    keyword);

                bds.Filter = filterExpression;
            }
            catch (Exception ex)
            {
                // Ghi log lỗi ra cửa sổ Output để debug nếu cần, tránh làm phiền người dùng
                System.Diagnostics.Debug.WriteLine("Lỗi tìm kiếm: " + ex.Message);
            }
        }
    }
}