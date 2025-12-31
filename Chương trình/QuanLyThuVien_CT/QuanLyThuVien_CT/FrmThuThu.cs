using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;
namespace QuanLyThuVien_CT
{
    public partial class FrmThuThu : Form
    {
        
        public FrmThuThu()
        {
            InitializeComponent();
        }
        KetNoi kn = new KetNoi();
        DataTable dt = new DataTable();
        BindingSource bds = new BindingSource();

        DataTable dtcv = new DataTable();


        void DieuHuongDuLieu()
        {
            // Xóa Binding cũ để tránh xung đột
            txtmatt.DataBindings.Clear();
            txttentt.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Clear();
            txtdc.DataBindings.Clear();
            txtemail.DataBindings.Clear();
            txtsdt.DataBindings.Clear();
            cbbcv.DataBindings.Clear();
            txttk.DataBindings.Clear();
            txtmk.DataBindings.Clear();

            // Binding dữ liệu mới
            txtmatt.DataBindings.Add("Text", bds, "MaTT");
            txttentt.DataBindings.Add("Text", bds, "HoTenTT");
            txtdc.DataBindings.Add("Text", bds, "DiaChi");
            txtemail.DataBindings.Add("Text", bds, "Email");
            txtsdt.DataBindings.Add("Text", bds, "SDT");
            txttk.DataBindings.Add("Text", bds, "TenTK");
            // Cẩn thận khi binding Mật khẩu, nên chỉ lấy khi cần
            txtmk.DataBindings.Add("Text", bds, "MK", true, DataSourceUpdateMode.Never); // Lấy giá trị nhưng không cập nhật ngược lại

            // Chức vụ
            cbbcv.DataBindings.Add("SelectedValue", bds, "ChucVu");

            // Ngày sinh
            dtpNgaySinh.DataBindings.Clear();
            Binding bNgaySinh = new Binding("Value", bds, "NgaySinh", true, DataSourceUpdateMode.OnPropertyChanged);
            // Xử lý giá trị DBNull hoặc rỗng (Giả định là ngày hôm nay)
            bNgaySinh.Format += (s, e) => { if (e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString())) e.Value = DateTime.Today; };
            dtpNgaySinh.DataBindings.Add(bNgaySinh);

            // Bổ sung sự kiện CurrentItemChanged để xử lý Giới tính
            bds.CurrentItemChanged -= Bds_CurrentItemChanged;
            bds.CurrentItemChanged += Bds_CurrentItemChanged;
        }
        private void Bds_CurrentItemChanged(object sender, EventArgs e)
        {
            if (bds.Current != null && bds.Current is DataRowView currentRow)
            {
                // Xử lý Giới tính
                string gioiTinh = currentRow["GioiTinh"] != DBNull.Value ? currentRow["GioiTinh"].ToString() : "";
                rdgtnam.Checked = gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase);
                rdgtnu.Checked = gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                // Khi BindingSource trống
                rdgtnam.Checked = false;
                rdgtnu.Checked = false;
            }
        }

        private void InitCombos()
        {
            // 1. Chức vụ (Nhân viên, Quản lý)
            DataTable dtChucVu = new DataTable();
            dtChucVu.Columns.Add("Text", typeof(string));
            dtChucVu.Rows.Add("Nhân viên");
            dtChucVu.Rows.Add("Quản lý");

            cbbcv.DataSource = dtChucVu;
            cbbcv.DisplayMember = "Text";
            cbbcv.ValueMember = "Text"; // Dùng Text làm Value luôn
            cbbcv.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void DoiTenCot()
        {
            dgvthuthu.Columns["MaTT"].HeaderText = "Mã Thủ thư";
            dgvthuthu.Columns["HoTenTT"].HeaderText = "Họ tên";
            dgvthuthu.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvthuthu.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvthuthu.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dgvthuthu.Columns["Email"].HeaderText = "Email";
            dgvthuthu.Columns["SDT"].HeaderText = "SĐT";
            dgvthuthu.Columns["ChucVu"].HeaderText = "Chức vụ";
            dgvthuthu.Columns["TenTK"].HeaderText = "Tên TK";
            dgvthuthu.Columns["MK"].HeaderText = "Mật khẩu";

            if (dgvthuthu.Columns.Contains("TrangThai"))
            {
                dgvthuthu.Columns["TrangThai"].HeaderText = "Trạng thái";
                // Có thể format lại hiển thị (VD: checkbox) nếu muốn
            }

            dgvthuthu.Columns["SDT"].Visible = false;
            dgvthuthu.Columns["TenTK"].Visible = false;

            // Ẩn cột mật khẩu (không nên hiển thị trực tiếp)
            // Đảm bảo cột MK (Mật khẩu) tồn tại trong DataTable
            if (dgvthuthu.Columns.Contains("MK"))
            {
                dgvthuthu.Columns["MK"].Visible = false;
            }

            // Điều chỉnh kích thước cột
            dgvthuthu.AutoResizeColumns();

        }


        void loaddata()
        {
            try
            {
                string spName = "sp_getthuthu";

                // 1. Tải dữ liệu gốc từ SQL vào biến 'dt'
                dt = kn.ExecuteSPQuery(spName, null);

                // 2. Gán vào BindingSource
                bds.DataSource = dt;
                dgvthuthu.DataSource = bds;

                // 3. Thiết lập hiển thị
                DieuHuongDuLieu();
                DoiTenCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }

        }
        private bool isUpdating = false;
        private bool isAdding = false;
        private void SetControlState(bool isEditing)
        {
            btnthemclear.Enabled = !isEditing;
            btnsua.Enabled = !isEditing;
            btnxoa.Enabled = !isEditing;

            btnthem.Visible = isEditing;
            btnhuy.Visible = isEditing;

            dgvthuthu.Enabled = !isEditing;

            // Các Controls nhập liệu
         //   txtmatt.Enabled = false; 

            if (!isEditing)
            {
                isAdding = false;
                isUpdating = false;
            }
        }


        public DateTime ngaySinh;
        public string nsformat;

        private ErrorProvider errorProvider1 = new ErrorProvider();
        private bool ValidateData()
        {
            // 1. Kiểm tra rỗng (Giữ nguyên như cũ)
            if (string.IsNullOrWhiteSpace(txttentt.Text) ||
                string.IsNullOrWhiteSpace(txtdc.Text) ||
                string.IsNullOrWhiteSpace(txtsdt.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text) ||
                string.IsNullOrWhiteSpace(txttk.Text) ||
                (isAdding && string.IsNullOrWhiteSpace(txtmk.Text)) ||
                cbbcv.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường bắt buộc.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 2. Kiểm tra SĐT (Check lại logic)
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
            DateTime birthDate = dtpNgaySinh.Value;
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                MessageBox.Show($"Thủ thư phải đủ 18 tuổi. (Tuổi hiện tại: {age})", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            return true;
        }


        private void FrmThuThu_Load(object sender, EventArgs e)
        {
            InitCombos();
            SetControlState(false);

            loaddata();

            // Định dạng DateTimePicker
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.MaxDate = DateTime.Today;

         
        }



        private void ShowError(Control control, string message)
        {
            // 1. Tô màu nền đỏ nhạt cảnh báo
            control.BackColor = Color.MistyRose;

            // 2. Hiện icon chấm than đỏ bên cạnh và tooltip thông báo
            errorProvider1.SetError(control, message);
        }

        private void ClearError(Control control)
        {
            // 1. Trả về màu trắng
            control.BackColor = Color.White;

            // 2. Xóa icon lỗi
            errorProvider1.SetError(control, "");
        }

        // =============================================================
        // XỬ LÝ SỐ ĐIỆN THOẠI (10 số, bắt đầu bằng 0)
        // =============================================================
        private void txtsdt_Leave(object sender, EventArgs e)
        {
            string sdt = txtsdt.Text.Trim();
            if (string.IsNullOrEmpty(sdt)) return; 

            // Regex: Bắt đầu bằng 0, theo sau là 9 chữ số
            if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                ShowError(txtsdt, "SĐT phải có 10 chữ số và bắt đầu bằng số 0.");
            }
            else
            {
                ClearError(txtsdt);
            }
        }

        private void txtsdt_TextChanged(object sender, EventArgs e)
        {
            // Khi người dùng đang sửa, tạm thời xóa lỗi để đỡ rối mắt
            ClearError(txtsdt);
        }

        // =============================================================
        // XỬ LÝ EMAIL (Đuôi @ufm.edu.vn)
        // =============================================================
        private void txtemail_Leave(object sender, EventArgs e)
        {
            string email = txtemail.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(email)) return;

            if (!email.EndsWith("@ufm.edu.vn"))
            {
                ShowError(txtemail, "Email phải thuộc tên miền @ufm.edu.vn");
            }
            else
            {
                ClearError(txtemail);
            }
        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {
            ClearError(txtemail);
        }

     
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            // Với DateTimePicker, ta check ngay khi thay đổi giá trị (ValueChanged) thay vì Leave
            DateTime birthDate = dtpNgaySinh.Value;
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                // Hiện lỗi ngay trên control ngày tháng
                errorProvider1.SetError(dtpNgaySinh, $"Thủ thư chưa đủ 18 tuổi! (Hiện tại: {age})");
            }
            else
            {
                errorProvider1.SetError(dtpNgaySinh, ""); // Xóa lỗi
            }
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            // 1. KIỂM TRA TRẠNG THÁI VÀ DỮ LIỆU
            if (!isAdding && !isUpdating)
            {
                MessageBox.Show("Vui lòng nhấn Thêm hoặc Sửa trước khi Lưu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateData())
            {
                return;
            }

            bool saveSuccess = false;
            string actionType = isAdding ? "Thêm" : "Cập nhật";
            // Chọn SP tương ứng
            string spName = isAdding ? "sp_CreateThuThu" : "sp_UpdateThuThu";

            try
            {
                // Lấy tham số
                Dictionary<string, object> parameters = GetThuThuParameters();

                // 2. THỰC THI SP
                kn.ExecuteSPNonQuery(spName, parameters);

                // 3. Nếu thành công, kết thúc chỉnh sửa trên BindingSource
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.EndEdit();
                }

                saveSuccess = true;
            }
            catch (SqlException sqlEx)
            {
                // Bắt lỗi CSDL và lỗi nghiệp vụ từ SP
                MessageBox.Show("Lỗi CSDL: " + sqlEx.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Hủy thao tác trên BindingSource nếu có lỗi
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.CancelEdit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chương trình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.CancelEdit();
                }
            }

            // 4. CẬP NHẬT GIAO DIỆN CUỐI CÙNG
            if (saveSuccess)
            {
                string hanhDong = isAdding ? "INSERT" : "UPDATE";
                Logger.GhiNhatKy(hanhDong, "ThuThu", txtmatt.Text.Trim());
                MessageBox.Show($"{actionType} thủ thư thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Quay về trạng thái xem
            SetControlState(false);
            loaddata();
            cbbcv.Enabled = true;


        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra có chọn Mã thủ thư chưa
            if (string.IsNullOrWhiteSpace(txtmatt.Text) || dgvthuthu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thủ thư cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bắt đầu chỉnh sửa trên DataRowView
            DataRowView currentRow = bds.Current as DataRowView;
            if (currentRow != null)
            {
                currentRow.BeginEdit();
            }

            // 2. Chuyển trạng thái Form
            isAdding = false;
            isUpdating = true;
            SetControlState(true);

            // 3. Vô hiệu hóa các trường không nên sửa
            cbbcv.Enabled = false;
            txttk.Enabled = false;

            txttentt.Focus();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            string maTT = txtmatt.Text.Trim();

            // 1. Kiểm tra Mã Thủ thư
            if (string.IsNullOrWhiteSpace(maTT))
            {
                MessageBox.Show("Vui lòng chọn thủ thư cần xóa (khóa)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận (Đổi nội dung thông báo cho phù hợp Soft Delete)
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn KHÓA tài khoản và ngưng hoạt động thủ thư [{maTT}]?\n\n" +
                "Lưu ý: Thủ thư này sẽ không thể đăng nhập được nữa, nhưng lịch sử giao dịch vẫn được giữ lại.",
                "Xác nhận Khóa tài khoản",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@MaTT", maTT }
            };

                    // 3. Gọi SP Soft Delete mới
                    kn.ExecuteSPNonQuery("sp_SoftDeleteThuThu", parameters);

                    // 4. Ghi Log
                    Logger.GhiNhatKy("LOCK_ACCOUNT", "ThuThu", maTT, "Khóa tài khoản thủ thư (Xóa mềm)");

                    // 5. Thông báo & Refresh
                    MessageBox.Show("Đã khóa tài khoản thủ thư thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();

                    // Reset form
                    SetControlState(false);
                    txtmatt.Clear();
                    // ... clear các box khác nếu muốn
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xử lý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnluu_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btntim_Click(object sender, EventArgs e)
        {
          
           
        }

        private void bttnload_Click(object sender, EventArgs e)
        {
            loaddata();
        }

        private void dgvthuthu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


    

        private void bttnload_Click_1(object sender, EventArgs e)
        {
           
            txttim.Clear();
            txttim.Focus();
        }


        private void AutoGenerateTenTK_MK(string maTT, string chucVu)
        {
            // 1. Validate MaTT
            if (string.IsNullOrWhiteSpace(maTT) || maTT.Length != 7 || !maTT.StartsWith("TT"))
            {
                txttk.Text = "";
                txtmk.Text = "";
                return;
            }

            // 2. Lấy nguyên 5 số cuối (không xoá số 0)
            string numPart = maTT.Substring(4); // "00045"

            // 3. Xác định prefix
            string prefixTK = "";
            if (chucVu.Equals("Quản lý", StringComparison.OrdinalIgnoreCase))
                prefixTK = "ql";
            else if (chucVu.Equals("Nhân viên", StringComparison.OrdinalIgnoreCase))
                prefixTK = "nv";
            else
            {
                txttk.Text = "";
                txtmk.Text = "";
                return;
            }

            // 4. Tạo ra TenTK = nv045
            string newTenTK = prefixTK + numPart;
            string newMK = newTenTK; // Mật khẩu mặc định = Tên TK

            // 5. Gán ra UI
            txttk.Text = newTenTK;
            txtmk.Text = newMK;

            // 6. Đồng bộ vào DataRow
            if (bds.Current is DataRowView drv)
            {
                if (drv.Row.Table.Columns.Contains("TenTK"))
                    drv["TenTK"] = newTenTK;

                if (drv.Row.Table.Columns.Contains("MK"))
                    drv["MK"] = newMK;
            }
        }
        private string GenerateNewMaTT()
        {
            string prefix = "TT";
      
            string sql = $"SELECT TOP 1 MaTT FROM ThuThu WHERE MaTT LIKE '{prefix}%' ORDER BY MaTT DESC";

            // Giá trị khởi tạo nếu chưa có thủ thư nào (TT00001)
            string newMaTT = $"{prefix}00001";

            try
            {
                DataTable dtMa = kn.ExcuteQuery1(sql); // Giả định kn.ExcuteQuery1 trả về DataTable hoặc null nếu lỗi/trống

                if (dtMa != null && dtMa.Rows.Count > 0)
                {
                    string lastMa = dtMa.Rows[0]["MaTT"].ToString(); // Ví dụ: TT00092

                    // Đảm bảo lastMa bắt đầu bằng prefix
                    if (lastMa.StartsWith(prefix) && lastMa.Length > prefix.Length)
                    {
                        // Lấy phần số (VD: 00092)
                        string numPartString = lastMa.Substring(prefix.Length);

                        if (int.TryParse(numPartString, out int num))
                        {
                            num++; 
                            newMaTT = prefix + num.ToString("D5");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi nếu truy vấn SQL thất bại (có thể do lỗi kết nối hoặc cú pháp)
                MessageBox.Show("Lỗi sinh mã thủ thư: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Trả về mã mặc định để người dùng có thể nhập thủ công nếu cần
            }

            return newMaTT;
        }
        private void btnthemclear_Click(object sender, EventArgs e)
        {
            try
            {
                isAdding = true;
                isUpdating = false;
                SetControlState(true);
                rdgtnam.Checked = true;
              


                bds.AddNew();

                // 2) Lấy DataRowView hiện tại
                if (bds.Current is DataRowView drv)
                {
                    string newMaTT = GenerateNewMaTT();

                    // Gán cho DataRow => Binding sẽ tự đẩy vào txtmatt
                    drv["MaTT"] = newMaTT;

                    // (Optional) nếu muốn chắc ăn:
                    txtmatt.Text = newMaTT;
                }

                // 3) Reset các control khác
                txttentt.Clear();
                dtpNgaySinh.Value = DateTime.Today;
                rdgtnam.Checked = false;
                rdgtnu.Checked = false;
                txtdc.Clear();
                txtemail.Clear();
                txtsdt.Clear();

                // Đặt lại combobox để user chọn, lúc đó SelectedIndexChanged sẽ chạy
                cbbcv.SelectedIndex = -1;

                txttk.Clear();
                txtmk.Clear();

                cbbcv.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuẩn bị chế độ thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetControlState(false);
            }


        }

     

        private void btnhuy_Click(object sender, EventArgs e)
        {
            if (isAdding || isUpdating)
            {
                bds.CancelEdit();
                SetControlState(false);
                loaddata(); // Tải lại dữ liệu gốc
                cbbcv.Enabled = true;
            }
        }

        private void cbbcv_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Chỉ thực hiện logic tự sinh khi đang ở chế độ Thêm mới và có giá trị được chọn
            if (!isAdding || cbbcv.SelectedValue == null || cbbcv.SelectedValue is DataRowView)
            {
                return;
            }

            string maTT = txtmatt.Text;
            string chucVu = cbbcv.SelectedValue.ToString(); // SelectedValue là "Nhân viên" hoặc "Quản lý"

            // Gọi hàm sinh TK/MK
            AutoGenerateTenTK_MK(maTT, chucVu);
        }
        private Dictionary<string, object> GetThuThuParameters()
        {
            // Lấy Giới tính
            string gioiTinh = rdgtnam.Checked ? "Nam" : (rdgtnu.Checked ? "Nữ" : null);

            // Lấy Chức vụ
            string chucVu = cbbcv.SelectedValue?.ToString();

            // Lưu ý: Cột TenTK và MK đã được tự động sinh trong chế độ Thêm, 
            // hoặc được binding/chỉnh sửa trong chế độ Sửa.
            var parameters = new Dictionary<string, object>
    {
        { "@MaTT", txtmatt.Text.Trim() },
        { "@HoTenTT", txttentt.Text.Trim()},
        { "@NgaySinh", dtpNgaySinh.Value.Date},
        { "@GioiTinh", gioiTinh ?? (object)DBNull.Value},
        { "@DiaChi", txtdc.Text.Trim()},
        { "@SDT", txtsdt.Text.Trim()},
        { "@Email", txtemail.Text.Trim()},
        { "@ChucVu", chucVu ?? (object)DBNull.Value},
        { "@TenTK", txttk.Text.Trim()},
        { "@MatKhau", txtmk.Text} // Gửi mật khẩu dạng text để SP hash
    };

            return parameters;
        }

        private void txttim_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy từ khóa và xử lý ký tự đặc biệt
                string keyword = txttim.Text.Trim();
                keyword = keyword.Replace("'", "''"); // Tránh lỗi cú pháp Filter của DataView
                keyword = keyword.Replace("[", "[[]"); // Xử lý ký tự [ nếu có
                keyword = keyword.Replace("%", "[%]"); // Xử lý ký tự % nếu có

                if (string.IsNullOrEmpty(keyword))
                {
                    // 2. Nếu ô tìm kiếm rỗng -> Hủy lọc -> Hiện lại toàn bộ
                    bds.RemoveFilter();
                }
                else
                {


                    string filterExpression = string.Format(
                  "MaTT LIKE '%{0}%' OR " +       // Mã
                  "HoTenTT LIKE '%{0}%' OR " +    // Tên
                  "SDT LIKE '%{0}%' OR " +        // SĐT
                  "Email LIKE '%{0}%' OR " +      // Email
                  "DiaChi LIKE '%{0}%' OR " +     // Địa chỉ
                  "ChucVu LIKE '%{0}%' OR " +     // Chức vụ (Nhân viên/Quản lý)
                  "GioiTinh LIKE '%{0}%' OR " +   // <--- ĐÃ THÊM GIỚI TÍNH (Nam/Nữ)
                  "TenTK LIKE '%{0}%'",           // Tên tài khoản
                  keyword);

                    // 4. Áp dụng bộ lọc
                    bds.Filter = filterExpression;
                }
            }
            catch (Exception ex)
            {
                // Không hiện MessageBox ở đây để tránh popup liên tục khi đang gõ
                // Có thể ghi log vào Console.WriteLine(ex.Message);
            }
        }

        private void rdsdt_Enter(object sender, EventArgs e)
        {

        }
    }
}
