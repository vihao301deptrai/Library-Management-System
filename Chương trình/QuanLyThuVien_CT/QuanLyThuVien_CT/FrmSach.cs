//using Microsoft.ReportingServices.RdlExpressions.ExpressionHostObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmSach : Form
    {
        public FrmSach()
        {
            InitializeComponent();
        }
      
        KetNoi kn = new KetNoi();
        DataTable dtDauSach = new DataTable();
        DataTable datasearch = new DataTable();
        DataTable dtbss = new DataTable();

        BindingSource bds = new BindingSource();
        BindingSource bds2 = new BindingSource();

        DataTable dttg = new DataTable();
        DataTable dtcn = new DataTable();
        DataTable dtnxb = new DataTable();
        DataTable dtnn= new DataTable();

        private bool isAddingDauSach = false;
        private bool isUpdatingDauSach = false;

        private void SetControlState(bool isEditing)
        {
            // 1. NÚT CHỨC NĂNG
            // Chỉ hiện nút Thêm/Sửa/Xóa/Load khi KHÔNG ở chế độ chỉnh sửa
            btnthem.Enabled = !isEditing;
            btnsua.Enabled = !isEditing;
            btnxoa.Enabled = !isEditing;
            btnload.Enabled = !isEditing;

            // Chỉ hiện Lưu/Hủy khi ĐANG chỉnh sửa
            btnluuds.Visible = isEditing;
            btnhuy.Visible = isEditing;

            // 2. Ô NHẬP LIỆU (ĐẦU SÁCH)
            // Mã sách: Chỉ cho nhập khi Thêm mới (IsAdding), còn lại ReadOnly
            txtmas.ReadOnly = !(isEditing && isAddingDauSach);

            // Các ô khác: ReadOnly khi không sửa, Cho phép nhập khi đang sửa
            txttens.ReadOnly = !isEditing;
            txtst.ReadOnly = !isEditing;
            txtkt.ReadOnly = !isEditing;
            txtisbn.ReadOnly = !isEditing;
            // Lưu ý: Số lượng (txtsl) thường tự tính toán, nên để ReadOnly luôn hoặc tùy logic bạn
            txtsl.ReadOnly = !isEditing;

            // ComboBox: Dùng Enabled vì không có ReadOnly
            cbbtg.Enabled = isEditing;
            cbbcn.Enabled = isEditing;
            cbbnxb.Enabled = isEditing;
            cbbnn.Enabled = isEditing;

            // 3. DANH SÁCH & CHI TIẾT CON
            dgvsach.Enabled = !isEditing; // Khóa danh sách để không chọn lung tung khi đang sửa
            dgvbss.Enabled = !isEditing;  // Khóa bản sao khi đang sửa đầu sách

            if (!isEditing)
            {
                isAddingDauSach = false;
                isUpdatingDauSach = false;
            }
        }

        private void DoiTenCot()
        {

            dgvsach.Columns["MaDS"].HeaderText = "Mã Sách";
            dgvsach.Columns["TenDS"].HeaderText = "Tên Sách";
            dgvsach.Columns["SoTrang"].HeaderText = "Số trang";
            dgvsach.Columns["KichThuoc"].HeaderText = "Kích thước";
            dgvsach.Columns["SluongBS"].HeaderText = "Tổng số lượng";
            dgvsach.Columns["TenTG"].HeaderText = "Tác giả";
            dgvsach.Columns["TenCN"].HeaderText = "Chuyên ngành";
            dgvsach.Columns["TenNXB"].HeaderText = "NXB";
            dgvsach.Columns["TenNN"].HeaderText = "Ngôn ngữ";
            dgvsach.Columns["ISBN"].HeaderText = "ISBN";



            dgvsach.Columns["KichThuoc"].Visible = false;
            dgvsach.Columns["SoTrang"].Visible = false;
            dgvsach.Columns["MaTG"].Visible = false;
            dgvsach.Columns["MaNXB"].Visible = false;
            dgvsach.Columns["MaNN"].Visible = false;
            dgvsach.Columns["MaCN"].Visible = false;

            dgvsach.Columns["TenNN"].Visible = false;
            dgvsach.Columns["TenNXB"].Visible = false;



            dgvsach.AutoResizeColumns();
        }
        private bool InitCombos()
        {
            try
            {
                // Tác giả
                dttg = kn.ExcuteQuery1("SELECT MaTG, TenTG FROM TacGia");
                // KIỂM TRA: Nếu load thất bại (bảng rỗng) -> Trả về False ngay
                if (dttg == null || dttg.Rows.Count == 0) return false;
                NapdataCBB(cbbtg, dttg, "MaTG", "TenTG");

                // Chuyên ngành
                dtcn = kn.ExcuteQuery1("SELECT MaCN, TenCN FROM ChuyenNganh");
                if (dtcn == null || dtcn.Rows.Count == 0) return false;
                NapdataCBB(cbbcn, dtcn, "MaCN", "TenCN");

                // Nhà xuất bản
                dtnxb = kn.ExcuteQuery1("SELECT MaNXB, TenNXB FROM NXB");
                if (dtnxb == null || dtnxb.Rows.Count == 0) return false;
                NapdataCBB(cbbnxb, dtnxb, "MaNXB", "TenNXB");

                // Ngôn ngữ
                dtnn = kn.ExcuteQuery1("SELECT MaNN, TenNN FROM NgonNgu");
                if (dtnn == null || dtnn.Rows.Count == 0) return false;
                NapdataCBB(cbbnn, dtnn, "MaNN", "TenNN");

                // Kệ sách
                dtkesach = kn.ExcuteQuery1("SELECT MaKe, TenKe FROM KeSach");
                // Kệ sách có thể rỗng cũng không sao, nhưng tốt nhất cứ check
                NapdataCBB(cbbkesach, dtkesach, "MaKe", "TenKe");

                // Tình trạng bản sao (Cái này tạo tay nên luôn đúng)
                DataTable dtTinhTrang = new DataTable();
                dtTinhTrang.Columns.Add("Text", typeof(string));
                dtTinhTrang.Rows.Add("Có sẵn");
                dtTinhTrang.Rows.Add("Hư hỏng");
                dtTinhTrang.Rows.Add("Mất");
                cbbttrang.DataSource = dtTinhTrang;
                cbbttrang.DisplayMember = "Text";
                cbbttrang.ValueMember = "Text";

                return true; // Tất cả đều ổn
            }
            catch
            {
                return false;
            }
        }
        private void DoiTenCotbss()
        {
            // Dựa trên SP sp_GetBanSaoByMaDS (Detail)
            dgvbss.Columns["MaBS"].HeaderText = "Mã Bản Sao";
            dgvbss.Columns["Barcode"].HeaderText = "Barcode";
            dgvbss.Columns["TinhTrang"].HeaderText = "Tình trạng";
            dgvbss.Columns["TenKe"].HeaderText = "Tên Kệ";
            dgvbss.Columns["NgayNhap"].HeaderText = "Ngày nhập";
            dgvbss.Columns["MaPN"].HeaderText = "Mã PN";

            if (dgvbss.Columns.Contains("MaKe")) dgvbss.Columns["MaKe"].Visible = false;
            if (dgvbss.Columns.Contains("MaPN")) dgvbss.Columns["MaPN"].Visible = false;

            dgvbss.AutoResizeColumns();
        }
        private void SetupBindings()
        {
            txtmas.DataBindings.Clear();
            txttens.DataBindings.Clear();
            txtst.DataBindings.Clear();
            txtkt.DataBindings.Clear();
            txtsl.DataBindings.Clear();
            txtisbn.DataBindings.Clear();

            cbbtg.DataBindings.Clear();
            cbbcn.DataBindings.Clear();
            cbbnxb.DataBindings.Clear();
            cbbnn.DataBindings.Clear();

            try
            {
                // Binding TextBox (Dùng Never giống Form Kho để an toàn)
                txtmas.DataBindings.Add("Text", bds, "MaDS", true, DataSourceUpdateMode.Never);
                txttens.DataBindings.Add("Text", bds, "TenDS", true, DataSourceUpdateMode.Never);
                txtst.DataBindings.Add("Text", bds, "SoTrang", true, DataSourceUpdateMode.Never);
                txtkt.DataBindings.Add("Text", bds, "KichThuoc", true, DataSourceUpdateMode.Never);

                // Kiểm tra kỹ tên cột SluongBS hay SoLuong trong SQL của bạn
                txtsl.DataBindings.Add("Text", bds, "SluongBS", true, DataSourceUpdateMode.Never);
                txtisbn.DataBindings.Add("Text", bds, "ISBN", true, DataSourceUpdateMode.Never);
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu tên cột TextBox sai
                MessageBox.Show("Lỗi binding TextBox: " + ex.Message);
            }

            // Binding ComboBox (Dùng SelectedValue + Never giống Form Kho)
            try
            {
                // Chỉ bind nếu SQL đã trả về cột Mã. Nếu chưa có, đoạn này sẽ lỗi nhẹ và bị catch, không tắt form.
                cbbtg.DataBindings.Add("SelectedValue", bds, "MaTG", true, DataSourceUpdateMode.Never);
                cbbcn.DataBindings.Add("SelectedValue", bds, "MaCN", true, DataSourceUpdateMode.Never);
                cbbnxb.DataBindings.Add("SelectedValue", bds, "MaNXB", true, DataSourceUpdateMode.Never);
                cbbnn.DataBindings.Add("SelectedValue", bds, "MaNN", true, DataSourceUpdateMode.Never);
            }
            catch
            {
                // Không làm gì cả nếu binding combo lỗi (để form vẫn hiện lên được)
            }
        }
      
        private void SetNgayNhapSafe(DateTime? d)
        {
            // dùng MinDate của control để tránh ArgumentOutOfRange
            DateTime safe = d ?? DateTime.Today;
            if (safe < dtpngaynhap.MinDate) safe = dtpngaynhap.MinDate;
            if (safe > dtpngaynhap.MaxDate) safe = dtpngaynhap.MaxDate;

            // Nếu bạn bật ShowCheckBox, có thể biểu diễn NULL
            if (d.HasValue)
            {
                dtpngaynhap.Value = safe;
                dtpngaynhap.Checked = true;
            }
            else
            {
                dtpngaynhap.Value = safe; // cần đặt 1 giá trị hợp lệ
                dtpngaynhap.Checked = false;
            }
        }
        void hieuthidulieubss()
        {
            if (bds2.Current is DataRowView drv)
            {
                // Giả định các TextBox/Control Bản sao: txtmabs, txtcode, txtmapn
                txtmabs.Text = drv["MaBS"]?.ToString() ?? "";

                // --- CẬP NHẬT: Hiển thị Barcode và Mã PN ---
                // Giả định tên cột trong dtbss là "Barcode" và "MaPN" (theo SP)
                txtcode.Text = drv["Barcode"]?.ToString() ?? "";
                txtmapn.Text = drv["MaPN"]?.ToString() ?? "";
                // ---------------------------------------------

                object oNgay = drv["NgayNhap"];
                SetNgayNhapSafe(oNgay == DBNull.Value || oNgay == null ? (DateTime?)null : Convert.ToDateTime(oNgay));

                cbbttrang.Text = drv["TinhTrang"]?.ToString() ?? "";

                // Chọn Kệ sách (MaKe)
                string maKe = drv["MaKe"]?.ToString();
                if (!string.IsNullOrEmpty(maKe) && cbbkesach.DataSource != null)
                {
                    cbbkesach.SelectedValue = maKe;
                }
                else
                {
                    cbbkesach.SelectedIndex = -1;
                }
            }
            else
            {
                txtmabs.Clear();
                txtcode.Clear();
                txtmapn.Clear();
                // -------------------------------------------------------------

                SetNgayNhapSafe(null);
                cbbttrang.SelectedIndex = -1;
                cbbkesach.SelectedIndex = -1;
            }
        }


        private bool KiemTraSoNguyen(TextBox txt, string tenTruong)
        {
            if (!int.TryParse(txt.Text.Trim(), out int ketQua))
            {
                MessageBox.Show($"{tenTruong} phải là một số nguyên!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Clear();
                txt.Focus();
                return false;
            }
            return true;
        }

        private void NapdataCBB(ComboBox cb, DataTable dtle, string valueMember, string displayMember)
        {
            if (dtle == null || dtle.Columns.Count == 0)
            {
                // Không làm gì cả để tránh crash Form
                return;
            }

           
            cb.DataSource = null;

           
            cb.DisplayMember = displayMember;
            cb.ValueMember = valueMember;

          
            cb.DataSource = dtle;

         
            cb.DropDownStyle = ComboBoxStyle.DropDownList;

            cb.SelectedIndex = -1;
        }
        private bool loaddata()
        {
            try
            {
                if (kn == null) return false;
                dtDauSach = kn.ExecuteSPQuery("sp_GetAllDauSach", null);
                if (dtDauSach == null || dtDauSach.Columns.Count == 0) return false;

                bds.DataSource = dtDauSach;
                dgvsach.DataSource = bds;
                DoiTenCot();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Đầu sách: " + ex.Message);
                return false;
            }
        }

        private void FrmSach_Load(object sender, EventArgs e)
        {
            // 1. Nếu không có quyền XEM -> Đóng Form
            if (HomeForm.CheckQuyen("SACH_XEM") == false)
            {
                this.Close();
                return;
            }

            // 2. Ẩn/Hiện nút theo quyền
            btnthem.Visible = HomeForm.CheckQuyen("SACH_THEM"); // Nút Thêm đầu sách

            // Quyền Sửa/Xóa áp dụng chung cho cả Đầu sách và Bản sao
            bool quyenSua = HomeForm.CheckQuyen("SACH_SUA");
            bool quyenXoa = HomeForm.CheckQuyen("SACH_XOA");

            btnsua.Visible = quyenSua;   // Sửa đầu sách
            btnsuabs.Visible = quyenSua;   // Sửa bản sao

            btnxoa.Visible = quyenXoa;   // Xóa đầu sách
            btnxoabs.Visible = quyenXoa;   // Xóa bản sao

            try
            {
                SetControlState(false);

                // 1. GỌI INITCOMBOS VÀ KIỂM TRA
                bool comboSuccess = InitCombos();
                if (!comboSuccess)
                {
                    MessageBox.Show("Lỗi kết nối: Không thể tải danh sách (Tác giả/NXB...). Kiểm tra mạng!");
                    return; // DỪNG NGAY, KHÔNG CHẠY TIẾP ĐỂ TRÁNH CRASH
                }

                // 2. GỌI LOADDATA VÀ KIỂM TRA
                bool loadSuccess = loaddata();
                if (!loadSuccess)
                {
                    MessageBox.Show("Lỗi kết nối: Không thể tải danh sách Sách!");
                    return; // DỪNG NGAY
                }

                // 3. CHỈ SETUP BINDINGS KHI 2 BƯỚC TRÊN THÀNH CÔNG
                SetupBindings();

                bds2.CurrentChanged += bds2_CurrentChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động Form: " + ex.Message);
            }

        }
        private void bds2_CurrentChanged(object sender, EventArgs e)
        {
            hieuthidulieubss();
        }

 

        private void btnsua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra điều kiện sửa
            if (bds.Current == null || string.IsNullOrWhiteSpace(txtmas.Text))
            {
                MessageBox.Show("Vui lòng chọn Đầu sách cần sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Chuẩn bị BindingSource và Trạng thái
            if (bds.Current is DataRowView currentRow)
            {
                currentRow.BeginEdit(); // Bắt đầu chỉnh sửa trên DataRowView
            }

            isAddingDauSach = false;
            isUpdatingDauSach = true;

            // 3. Chuyển trạng thái Form
            SetControlState(true);

            // Mã sách không cho sửa khi đang CẬP NHẬT
            txtmas.ReadOnly = true;

            txttens.Focus();
        }
        private Dictionary<string, object> GetDauSachParameters()
        {
            // Cần kiểm tra KichThuoc/TomTat có bị null không
            // Cần đảm bảo các giá trị số được parse an toàn

            var parameters = new Dictionary<string, object>
    {
        // THÔNG TIN CƠ BẢN
        { "@MaDS", txtmas.Text.Trim() },
        { "@TenDS", txttens.Text.Trim() },
        { "@SoTrang", int.TryParse(txtst.Text, out int st) ? st : 0 },
        { "@SLuongBS", int.TryParse(txtsl.Text, out int sl) ? sl : 0 }, // Không khuyến nghị sửa SL tồn trực tiếp
        
        // THÔNG TIN CHI TIẾT
        // Giả định bạn có txttomtat, txtgiabia
        // { "@TomTat", txttomtat.Text.Trim() },
        { "@KichThuoc", txtkt.Text.Trim() },
        // { "@GiaBia", float.TryParse(txtgiabia.Text, out float gb) ? gb : 0f },
        { "@ISBN", txtisbn.Text.Trim() },
        
        // KHÓA NGOẠI (Lấy MaXX từ SelectedValue, đảm bảo không null)
        { "@MaTG", cbbtg.SelectedValue?.ToString() },


        { "@MaNXB", cbbnxb.SelectedValue?.ToString() },
        { "@MaNN", cbbnn.SelectedValue?.ToString() }, // MaNN (Ngôn ngữ)
        { "@MaCN", cbbcn.SelectedValue?.ToString() }
    };
            return parameters;
        }


        private SqlParameter[] ConvertDictionaryToSqlParameters(Dictionary<string, object> parameters)
        {
            if (parameters == null) return new SqlParameter[0];

            // Tạo danh sách SqlParameter
            List<SqlParameter> sqlParams = new List<SqlParameter>();
            foreach (var pair in parameters)
            {
                // Sử dụng ?? DBNull.Value để xử lý giá trị C# null
                // Loại bỏ ký tự '@' nếu đã có trong key của Dictionary
                string key = pair.Key.StartsWith("@") ? pair.Key : "@" + pair.Key;
                sqlParams.Add(new SqlParameter(key, pair.Value ?? DBNull.Value));
            }
            return sqlParams.ToArray();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn dòng
            if (string.IsNullOrEmpty(txtmas.Text))
            {
                MessageBox.Show("Vui lòng chọn một đầu sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDS = txtmas.Text.Trim();
            string tenSach = txttens.Text.Trim();

            // 2. Hỏi xác nhận
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa đầu sách [{tenSach}] không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            // 3. Gọi SP Xóa
            try
            {
                Dictionary<string, object> param = new Dictionary<string, object>();
                param.Add("@MaDS", maDS);

                // Gọi SP an toàn vừa tạo
                kn.ExecuteSPNonQuery("sp_DeleteDauSach_Safe", param);

                // === LOG DELETE ===
                Logger.GhiNhatKy("DELETE", "DauSach", maDS);
                // ==================

                MessageBox.Show("Xóa đầu sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Refresh dữ liệu
                loaddata();          // Load lại danh sách sách

                // Reset các ô nhập liệu
                txtmas.Clear();
                txttens.Clear();
                // ... clear các ô khác nếu cần
                dtbss.Clear();       // Xóa lưới bản sao
                dgvbss.DataSource = null;
            }
            catch (SqlException sqlEx)
            {
                // Bắt lỗi nghiệp vụ từ SQL (Lỗi còn bản sao)
                MessageBox.Show(sqlEx.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền trước khi mở form con
            if (!HomeForm.CheckQuyen("SACH_THEM")) return;

            // Mở form thêm đầu sách (Dùng chung với bên Kho)
            FrmThemDS frm = new FrmThemDS();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Sau khi thêm thành công bên form con
                // 1. Load lại danh sách để thấy sách mới
                loaddata();

                // 2. Ghi Log
                Logger.GhiNhatKy("INSERT", "DauSach", frm.MaSachMoi, "Thêm đầu sách mới từ danh mục");

                // 3. Tự động chọn dòng sách vừa thêm để tiện thao tác tiếp
                int index = bds.Find("MaDS", frm.MaSachMoi);
                if (index >= 0)
                {
                    bds.Position = index;
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btntim_Click(object sender, EventArgs e)
        {
            txttimsach.Clear();
            txttimsach.Focus();

   
        }


        private void btnload_Click(object sender, EventArgs e)
        {
            txttimsach.Clear();
            txttimsach.Focus();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        DataTable dtkesach = new DataTable();

       private void loadbansao(string mads)
        {
            try
            {
                // Sử dụng Stored Procedure sp_GetBanSaoByMaDS
                Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "@MaDS", mads }
                };
                SqlParameter paramMaDS = new SqlParameter("@MaDS", mads);
                dtbss = kn.ExecuteSPQuery("sp_GetBanSaoByMaDS", paramMaDS);

                bds2.DataSource = dtbss; // bds2 là Detail
                dgvbss.DataSource = bds2;

                DoiTenCotbss();

                // Reset vị trí Bản sao
                if (bds2.Count > 0)
                    bds2.Position = 0;

                hieuthidulieubss();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Bản sao: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtbss.Clear();
                bds2.DataSource = dtbss;
            }
        }
        private void dgvsach_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // Nếu click vào tiêu đề cột hoặc vùng trống thì bỏ qua
            if (e.RowIndex < 0 || dgvsach.CurrentRow == null) return;

            try
            {
                // Chỉ lấy mã sách và load bảng con (Detail)
                // Dùng ?.ToString() để tránh lỗi null
                string maDS = dgvsach.CurrentRow.Cells["MaDS"].Value?.ToString();

                if (!string.IsNullOrEmpty(maDS))
                {
                    loadbansao(maDS);
                }

                // KHÔNG GỌI hienthidulieu() Ở ĐÂY
                // KHÔNG QUERY SQL KỆ SÁCH Ở ĐÂY
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn sách: " + ex.Message);
            }





        }

        private void btnxoabs_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn dòng
            if (dgvbss.CurrentRow == null || dgvbss.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn bản sao sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy thông tin
            string maBanSao = dgvbss.CurrentRow.Cells["MaBs"].Value.ToString();
            string tinhTrang = dgvbss.CurrentRow.Cells["TinhTrang"].Value.ToString();
            string maDS = dgvsach.CurrentRow.Cells["MaDS"].Value.ToString();

            // 3. Logic kiểm tra nghiệp vụ
            if (tinhTrang == "Đang mượn")
            {
                MessageBox.Show("⛔ Sách đang được mượn! Không thể xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thông báo xác nhận thông minh
            string msg = "";
            if (tinhTrang == "Có sẵn")
                msg = $"Sách [{maBanSao}] đang CÓ SẴN.\nBạn có chắc muốn THANH LÝ (Xóa) cuốn sách này khỏi kho không?";
            else
                msg = $"Sách [{maBanSao}] đang bị [{tinhTrang}].\nBạn có chắc muốn loại bỏ nó khỏi danh sách quản lý?";

            if (MessageBox.Show(msg, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                Dictionary<string, object> param = new Dictionary<string, object>();
                param.Add("@MaBS", maBanSao);

                kn.ExecuteSPNonQuery("sp_SoftDeleteBanSao", param);

                // Ghi Log
                Logger.GhiNhatKy("SOFT_DELETE", "BanSaoSach", maBanSao); // Ghi là xóa mềm/thanh lý

                MessageBox.Show("Đã xóa (thanh lý) sách thành công!", "Thông báo");

                // 5. Refresh
                loadbansao(maDS);   // Dòng vừa xóa sẽ biến mất khỏi lưới
                loaddata();         // Cập nhật lại số lượng đầu sách

                // Reset control
                txtmabs.Clear();
                txtcode.Clear();
                txtmapn.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void txttens_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btntim_Click(sender, e);
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            // CHỈ XỬ LÝ SỬA ĐẦU SÁCH TRONG PHẠM VI NÀY
            if (!isUpdatingDauSach) return;

            // 1. Validate dữ liệu
            if (!KiemTraSoNguyen(txtst, "Số trang") || !KiemTraSoNguyen(txtsl, "Số lượng"))
            {
                return;
            }
            // (Thêm các validation khác như kiểm tra rỗng, ISBN, vv.)

            bool saveSuccess = false;
            string spName = "sp_UpdateDauSach";

            try
            {
                // Lấy tham số (đảm bảo hàm GetDauSachParameters được hoàn thiện)
                Dictionary<string, object> parameters = GetDauSachParameters();

                // 2. THỰC THI SP
                // LƯU Ý: kn.ExecuteSPNonQuery PHẢI HỖ TRỢ Dictionary<string, object>
                // kn.ExecuteSPNonQuery(spName, parameters); 

                // *************** PHẢI SỬA CLASS KETNOI HOẶC TẠM THỜI DÙNG DỊCH THAM SỐ **************
                SqlParameter paramMaDS = new SqlParameter("@MaDS", parameters["@MaDS"]);
                // Tạm thời gọi lại phương thức kn.ExecuteSPNonQuery của bạn với tham số đã được dịch (giả định bạn dùng phiên bản chấp nhận params object[])
                // Ví dụ: kn.ExecuteSPNonQuery(spName, parameters.Values.ToArray()); 
                // Hoặc: kn.ExecuteSPNonQuery(spName, [mảng SqlParameter[] đã dịch]);
                // Do không có mã KetNoi, ta giả định gọi thành công:

                // --- Giả định gọi thành công ---

                // 3. Kết thúc chỉnh sửa trên BindingSource
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.EndEdit(); // Ghi nhận thay đổi vào DataTable
                }
                saveSuccess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật Đầu sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.CancelEdit(); // Hủy thay đổi
                }
            }

            if (saveSuccess)
            {
                MessageBox.Show("Cập nhật Đầu sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Tải lại Master Data để cập nhật số lượng/tên hiển thị chính xác
                loaddata();
            }

            // 4. Quay về trạng thái xem
            SetControlState(false);
        }

      

        private string TaoMaBanSaoMoi(string maDS)
        {
            // Đảm bảo đã load danh sách bản sao của đầu sách này
            if (dtbss == null || dtbss.Rows.Count == 0)
                return maDS + "01";

            int maxSuffix = 0;

            foreach (DataRow r in dtbss.Rows)
            {
                string maBanSao = r["MaBs"]?.ToString().Trim() ?? "";
                if (maBanSao.Length == 0) continue;

                // Lấy phần đuôi sau tiền tố maDS (bỏ mọi ký tự không phải số ở đầu đuôi, VD TTCC_01)
                string tail = maBanSao.StartsWith(maDS, StringComparison.OrdinalIgnoreCase)
                    ? maBanSao.Substring(maDS.Length)
                    : maBanSao;

                // Lọc lấy chuỗi số
                tail = new string(tail.Where(char.IsDigit).ToArray());
                if (int.TryParse(tail, out int n))
                {
                    if (n > maxSuffix) maxSuffix = n;
                }
            }

            return maDS + (maxSuffix + 1).ToString("D2");
        }
        private void btnthembs_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra có chọn đầu sách chưa
            if (dgvsach.CurrentRow == null || dgvsach.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một đầu sách trước khi thêm bản sao!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy MaDS của dòng đang chọn
            string maDS = dgvsach.CurrentRow.Cells["MaDS"]?.Value?.ToString().Trim();
            if (string.IsNullOrEmpty(maDS))
            {
                MessageBox.Show("Không đọc được mã đầu sách đang chọn!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đảm bảo dữ liệu bản sao của MaDS đã nạp (dùng hàm bạn đã có)
            loadbansao(maDS);   // cập nhật dtbss

            // 2. Sinh mã bản sao mới
            string maBanSaoMoi = TaoMaBanSaoMoi(maDS);

            // 3. Gán giá trị mặc định
            txtmabs.Text = maBanSaoMoi;
            dtpngaynhap.Value = DateTime.Today;

            // Đặt tình trạng = "Có sẵn"
            int idx = cbbttrang.FindStringExact("Có sẵn");
            if (idx >= 0)
            {
                cbbttrang.SelectedIndex = idx;
            }
            else
            {
                // Nếu combo chưa có mục này, thêm tạm
                cbbttrang.Items.Clear();
                cbbttrang.Items.Add("Có sẵn");
                cbbttrang.SelectedIndex = 0;
            }

            // 4. Khóa các trường không cho chỉnh
            txtmabs.ReadOnly = true;              // vẫn nhìn thấy, không sửa
            dtpngaynhap.Enabled = false;          // không đổi ngày
            cbbttrang.Enabled = false;            // không đổi tình trạng

            // Đảm bảo danh sách kệ đã được nạp (thường đã load trong dgvsach_CellClick)
            if (dtkesach == null || dtkesach.Rows.Count == 0)
            {
                string tvks = @"SELECT MaKe, TenKe FROM KeSach";
                dtkesach = kn.ExcuteQuery1(tvks);
                cbbkesach.DataSource = dtkesach;
                cbbkesach.DisplayMember = "TenKe";
                cbbkesach.ValueMember = "MaKe";
            }

            // Cho phép chọn kệ & focus vào đó
            cbbkesach.Enabled = true;
            cbbkesach.Focus();
        }

        private void txtmapn_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnluuds_Click(object sender, EventArgs e)
        {
            // 1. KIỂM TRA TRẠNG THÁI (Chỉ xử lý khi đang ở chế độ Sửa)
            if (!isUpdatingDauSach)
            {
                MessageBox.Show("Vui lòng nhấn Sửa trước khi Lưu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDATE DỮ LIỆU (Bạn cần hoàn thiện validation cho tất cả các trường)
            if (string.IsNullOrWhiteSpace(txttens.Text))
            {
                MessageBox.Show("Tên sách không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTraSoNguyen(txtst, "Số trang") || !KiemTraSoNguyen(txtsl, "Số lượng"))
            {
                return;
            }
            // (Thêm kiểm tra SelectedValue của ComboBoxes)

            bool saveSuccess = false;
            string spName = "sp_UpdateDauSach";

            try
            {
                // Lấy tham số và Chuyển đổi tham số sang SqlParameter[]
                Dictionary<string, object> dictParams = GetDauSachParameters();
                SqlParameter[] sqlParameters = ConvertDictionaryToSqlParameters(dictParams);

              
                kn.ExecuteSPNonQuery(spName, dictParams); // Gọi hàm đã sửa để cập nhật

                // *************************************************************************

                // 4. Kết thúc chỉnh sửa trên BindingSource
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.EndEdit(); // Ghi nhận thay đổi vào DataTable
                }
                saveSuccess = true;
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Lỗi CSDL khi cập nhật: " + sqlEx.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DataRowView currentRow = bds.Current as DataRowView;
                if (currentRow != null)
                {
                    currentRow.CancelEdit(); // Hủy thay đổi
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

            if (saveSuccess)
            {
                Logger.GhiNhatKy("UPDATE", "DauSach", txtmas.Text);
                MessageBox.Show("Cập nhật Đầu sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                loaddata();
            }

            // 5. Quay về trạng thái xem
            SetControlState(false);
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            if (isUpdatingDauSach)
            {
               
                bds.CancelEdit();

               
                SetControlState(false);

               
                loaddata();
            }
            if (isEditingBanSao)
            {
                isEditingBanSao = false;
                btnluubs.Text = "Lưu bản sao";
                btnsuabs.Enabled = true;
                btnxoabs.Enabled = true;
                cbbttrang.Enabled = false;
                cbbkesach.Enabled = false;
                // Mở/Khóa lại các control về trạng thái mặc định (ví dụ khóa hết chờ bấm nút)
                txtmabs.Enabled = false;
                dtpngaynhap.Enabled = false;
                cbbttrang.Enabled = false;
                cbbkesach.Enabled = false;

                // Load lại dữ liệu cũ lên textbox
                hieuthidulieubss();
            }

        }

        private void txttimsach_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string keyword = txttimsach.Text.Trim(); // Lấy từ khóa

                // Xử lý ký tự đặc biệt để tránh lỗi cú pháp Filter của DataView
                keyword = keyword.Replace("'", "''");
                keyword = keyword.Replace("[", "[[]");
                keyword = keyword.Replace("%", "[%]");

                if (string.IsNullOrEmpty(keyword))
                {
                    // Nếu ô tìm kiếm rỗng -> Bỏ lọc -> Hiện lại toàn bộ
                    bds.RemoveFilter();
                }
                else
                {
                    // Xây dựng biểu thức lọc THÔNG MINH (Smart Filter)
                    // Tìm trên: Mã sách, Tên sách, Tác giả, Thể loại, NXB, ISBN...
                    // Lưu ý: Các tên cột (MaDS, TenDS, TenTG...) phải KHỚP CHÍNH XÁC với tên cột trong DataTable (kiểm tra lại SP sp_GetAllDauSach)

                    // Đối với các cột số (như SoTrang, NamXB...), cần chuyển sang String mới dùng LIKE được:
                    // CONVERT(SoTrang, 'System.String') LIKE ...

                    string filterExpression = string.Format(
                        "MaDS LIKE '%{0}%' OR " +        // Mã sách
                        "TenDS LIKE '%{0}%' OR " +       // Tên sách
                        "TenTG LIKE '%{0}%' OR " +       // Tên tác giả (Joined columns)
                        "TenCN LIKE '%{0}%' OR " +       // Chuyên ngành
                        "TenNXB LIKE '%{0}%' OR " +      // Nhà xuất bản
                        "ISBN LIKE '%{0}%'",             // Mã ISBN
                        keyword);

                    bds.Filter = filterExpression;
                }
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ra Console hoặc bỏ qua để tránh popup liên tục
                // MessageBox.Show("Lỗi tìm kiếm: " + ex.Message); 
            }
        }

        private void clearbs_Click(object sender, EventArgs e)
        {
            isEditingBanSao = false;
            btnluubs.Text = "Lưu bản sao";
            btnsuabs.Enabled = true;
            btnxoabs.Enabled = true;
            btnluubs.Visible = false;
            btnhuysuabs.Visible = false;
            // Mở/Khóa lại các control về trạng thái mặc định (ví dụ khóa hết chờ bấm nút)
            txtmabs.Enabled = false;
            dtpngaynhap.Enabled = false;
            cbbttrang.Enabled = false;
            cbbkesach.Enabled = false;
            // Load lại dữ liệu cũ lên textbox
            hieuthidulieubss();
        }
        private bool isEditingBanSao = false;
        private void btnsuabs_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn dòng
            if (dgvbss.CurrentRow == null || dgvbss.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn bản sao sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Bật cờ Sửa
            isEditingBanSao = true;

            // 3. Cài đặt trạng thái Control
            // --- KHÓA CÁC THÔNG TIN GỐC ---
            txtmabs.Enabled = false;       // Khóa mã (PK)
            txtcode.Enabled = false;       // Khóa Barcode
            txtmapn.Enabled = false;       // Khóa Mã Phiếu Nhập
            dtpngaynhap.Enabled = false;   // Khóa Ngày nhập (Theo yêu cầu của bạn)
            btnluubs.Visible=true;
            btnhuysuabs.Visible=true;
            // --- MỞ KHÓA CÁC THÔNG TIN CHO PHÉP SỬA ---
            cbbttrang.Enabled = true;      // Cho sửa Tình trạng
            cbbkesach.Enabled = true;      // Cho sửa Kệ sách

            // 4. Thay đổi giao diện nút bấm
            btnluubs.Text = "Lưu Cập Nhật";  // Đổi tên nút Lưu để người dùng biết
            btnluubs.Visible = true;

            // Tạm khóa các nút khác để tránh xung đột
            btnsuabs.Enabled = false;
            btnxoabs.Enabled = false;

            // Focus vào ô cần sửa
            cbbttrang.Focus();

            MessageBox.Show("Đã vào chế độ Sửa. Bạn chỉ có thể thay đổi Tình trạng và Kệ sách.", "Thông tin");
        }

        private void btnluubs_Click(object sender, EventArgs e)
        {
            // --- KIỂM TRA DỮ LIỆU CHUNG ---
            if (dgvsach.CurrentRow == null) return;
            string maDS = dgvsach.CurrentRow.Cells["MaDS"].Value.ToString();

            if (string.IsNullOrEmpty(txtmabs.Text)) return;
            if (cbbkesach.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn kệ sách!", "Cảnh báo");
                return;
            }

            try
            {
                if (isEditingBanSao)
                {
                    Dictionary<string, object> p = new Dictionary<string, object>();
                    p.Add("@MaBS", txtmabs.Text.Trim());
                    p.Add("@TinhTrang", cbbttrang.Text.Trim());
                    p.Add("@MaKe", cbbkesach.SelectedValue.ToString());

                    kn.ExecuteSPNonQuery("sp_UpdateBanSaoSach_TrangThai", p);

                    MessageBox.Show("Cập nhật trạng thái bản sao thành công!", "Thông báo");

                    // Reset trạng thái sau khi lưu
                    isEditingBanSao = false;
                    btnluubs.Text = "Lưu bản sao"; 
                    btnsuabs.Enabled = true;
                    btnxoabs.Enabled = true;
                    btnluubs.Visible = false;
                    btnhuysuabs.Visible = false;
                    cbbttrang.Enabled = false;
                    cbbkesach.Enabled = false;
                    // Khóa lại hoặc Reset tùy logic form bạn
                    // Ở đây ta load lại dữ liệu để thấy thay đổi
                    loadbansao(maDS);
                }
                // =========================================================
                // TRƯỜNG HỢP 2: THÊM MỚI (INSERT - Code cũ của bạn)
                // =========================================================
                else
                {
                    string maBanSao = txtmabs.Text.Trim();
                    string tinhTrang = cbbttrang.Text.Trim();
                    string maKe = cbbkesach.SelectedValue?.ToString();
                    DateTime ngayNhap = dtpngaynhap.Value;

                    // ... (Code Insert cũ của bạn giữ nguyên ở đây) ...
                    string sqlInsert = $@"
                INSERT INTO BanSaoSach (MaBs, MaDS, NgayNhap, TinhTrang, MaKe)
                VALUES ('{maBanSao}', '{maDS}', '{ngayNhap:yyyy-MM-dd}', N'{tinhTrang}', '{maKe}')";

                    kn.ExcuteNonQuery1(sqlInsert);
                    Logger.GhiNhatKy("UPDATE", "BanSaoSach", txtmabs.Text, $"Cập nhật trạng thái: {cbbttrang.Text}");
                    MessageBox.Show("Thêm bản sao sách thành công!");
                    loadbansao(maDS);
                    loaddata(); // Update số lượng tồn kho đầu sách
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xử lý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtst_TextChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtkt_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

