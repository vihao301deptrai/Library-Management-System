using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmPhieuMuon : Form
    {

        public enum TrangThaiPhieu
        {
            VIEW = 0,         
            NEW_PHIEU = 1,
           ADDING_BOOK = 2
        }



        private TrangThaiPhieu currentState = TrangThaiPhieu.VIEW;
        private bool _isBinding = false;

        public FrmPhieuMuon()
        {
            InitializeComponent();

        }
        KetNoi kn = new KetNoi();
        DataTable dtpm = new DataTable();
        DataTable dtctpm = new DataTable();
        BindingSource bds = new BindingSource();
        BindingSource bdsctpm = new BindingSource();
        //DataTable dldocgia = new DataTable();
        DataTable dtdg = new DataTable();
        DataTable dtbansaosach = new DataTable();


        private void SetState_View()
        {
            currentState = TrangThaiPhieu.VIEW;

            // --- 1. NHÓM TAB LẬP PHIẾU (HEADER) ---
            // Hiện
            btnclear.Visible = true;       // Nút "Lập phiếu mới"
            btnclear.Enabled = true;

            // Kiểm tra quyền Xóa phiếu trước khi hiện
            bool canDelete = HomeForm.CheckQuyen("MT_XOA");
            btnxoa.Visible = canDelete;
            btnxoa.Enabled = canDelete;

            // Kiểm tra quyền Sửa phiếu trước khi hiện
            bool canEdit = HomeForm.CheckQuyen("MT_SUA");
            btnktradk.Visible = canEdit;   // Nút "Sửa ngày mượn"
            btnktradk.Enabled = canEdit;

            // Ẩn
            btnthemphieu.Visible = false;  // Nút Lưu phiếu
            btnreload.Visible = false;     // Nút Hủy/Reload

            // Khóa các control nhập liệu Header
            dtpnmuon.Enabled = false;
            cbbdocgia.Enabled = false;


            // --- 2. NHÓM TAB CHI TIẾT (DETAIL) ---
            // Hiện
            btnxoact.Visible = canDelete;  // Nút Xóa sách khỏi phiếu
            btnxoact.Enabled = canDelete;

            btngiahan.Visible = canEdit;   // Nút Gia hạn
            btngiahan.Enabled = canEdit;

            btntra.Visible = canEdit;      // Nút Trả sách
            btntra.Enabled = canEdit;

            // Ẩn
            btnthemsach.Visible = false;       // Nút Thêm sách vào phiếu
            btnhoanthanhthem.Visible = false;  // Nút Hoàn thành

            // Khóa các control nhập liệu Detail
            cbbtensach1.Enabled = false;
            cbbbss1.Enabled = false;
            nbsngh.Enabled = true;
        }


        private void SetState_Clear()
        {
            currentState = TrangThaiPhieu.NEW_PHIEU;

            // --- 1. NHÓM TAB LẬP PHIẾU ---
            // Ẩn các nút thao tác trên phiếu cũ
            btnclear.Visible = false;
            btnxoa.Visible = false;
            btnktradk.Visible = false;

            // Hiện các nút thao tác cho phiếu mới
            btnthemphieu.Visible = true;
            btnthemphieu.Enabled = true;
            btnthemphieu.Text = "Tạo Phiếu"; // Đặt tên rõ ràng

            btnreload.Visible = true;
            btnreload.Enabled = true;

            // Mở khóa nhập liệu Header
            dtpnmuon.Enabled = true;
            cbbdocgia.Enabled = true;
            cbbdocgia.Focus();

            // --- 2. NHÓM TAB CHI TIẾT ---
            // Ẩn hết vì chưa tạo phiếu xong
            btnthemsach.Visible = false;
            btnhoanthanhthem.Visible = false;
            btnxoact.Visible = false;
            btngiahan.Visible = false;
            btntra.Visible = false;
        }


        private void SetState_AddingBook()
        {
            currentState = TrangThaiPhieu.ADDING_BOOK;

            // --- 1. NHÓM TAB LẬP PHIẾU ---
            // Khóa Header lại
            dtpnmuon.Enabled = false;
            cbbdocgia.Enabled = false;

            // Ẩn nút tạo phiếu đi vì đã tạo xong rồi
            btnthemphieu.Visible = false;

            // Vẫn hiện nút Hủy (Reload) phòng khi muốn thoát ra giữa chừng
            btnreload.Visible = true;

            // --- 2. NHÓM TAB CHI TIẾT ---
            // Hiện nút nhập sách
            btnthemsach.Visible = true;
            btnthemsach.Enabled = true;

            btnhoanthanhthem.Visible = true;
            btnhoanthanhthem.Enabled = true;

            // Ẩn các nút thao tác khác để người dùng tập trung nhập sách
            btnxoact.Visible = false;
            btngiahan.Visible = false;
            btntra.Visible = false;

            // Mở khóa nhập liệu Detail
            cbbtensach1.Enabled = true;
            cbbbss1.Enabled = true;
            nbsngh.Enabled = true;
            nbsngh.Value = 0;

            cbbtensach1.Focus();
        }

        private void DoiTenCotPM()
        {

            dgvpm.Columns[0].HeaderText = "Mã phiếu";
            dgvpm.Columns[1].HeaderText = "Mã độc giả";
            dgvpm.Columns[2].HeaderText = "Số thủ thư";
            dgvpm.Columns[3].HeaderText = "Ngày mượn";
            dgvpm.Columns[4].HeaderText = "Số lượng";

            dgvpm.Columns["TrangThaiFilter"].Visible = false;


        }
        private void DoiTenCotCTPM()
        {
       
            dgvctmt.Columns[0].HeaderText = "Mã bản sao";
            dgvctmt.Columns[1].HeaderText = "Hạn trả";
            dgvctmt.Columns[2].HeaderText = "Số ngày gia hạn";
            dgvctmt.Columns[3].HeaderText = "Ngày trả thực tế";
            dgvctmt.Columns[4].HeaderText = "Tình trạng";
            dgvctmt.Columns[5].HeaderText = "Tên sách";

        }


        private void BindingPM()
        {
         
            txtmapm.DataBindings.Clear();
            cbbdocgia.DataBindings.Clear();
            txtmatt.DataBindings.Clear();
            dtpnmuon.DataBindings.Clear();
            txtslm.DataBindings.Clear();

           
            txtmapm.DataBindings.Add("Text", bds, "MAPM", true, DataSourceUpdateMode.Never);
            cbbdocgia.DataBindings.Add("SelectedValue", bds, "MADG", true, DataSourceUpdateMode.Never); // Dùng SelectedValue cho ComboBox
            txtmatt.DataBindings.Add("Text", bds, "MaTT", true, DataSourceUpdateMode.Never);
            dtpnmuon.DataBindings.Add("Value", bds, "NgayMuon", true, DataSourceUpdateMode.Never);
            txtslm.DataBindings.Add("Text", bds, "SoluongMuon", true, DataSourceUpdateMode.Never);
        }



        public void NapdataCBB(ComboBox cb, string query, string displayMember, string valueMember)
        {
            try
            {
                DataTable dt = kn.ExcuteQuery1(query);
                cb.DataSource = dt;
                cb.DisplayMember = displayMember;
                cb.ValueMember = valueMember;
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)        
            {
                MessageBox.Show("Lỗi nạp dữ liệu ComboBox: " + ex.Message);
            }
        }
        private void InitCombos()
        {
            // Tác giả
            string tvdg = "SELECT MaDG, Hoten FROM DocGia";
            NapdataCBB(cbbdocgia, tvdg, "MaDG", "MaDG");

            // Chuyên ngành
            string tvds = "SELECT Mads, Tends FROM dausach";
            NapdataCBB(cbbtensach1, tvds, "Tends", "mads");

            DataTable dtTinhTrang = new DataTable();
            dtTinhTrang.Columns.Add("Text", typeof(string));

            dtTinhTrang.Rows.Add("Đang mượn");
            dtTinhTrang.Rows.Add("Đã trả");
            dtTinhTrang.Rows.Add("Trả trễ hạn");   // nếu có trạng thái này trong DB
            dtTinhTrang.Rows.Add("Quá hạn chưa trả");   // thêm gì thì tùy bạn

            cbbtinhtrangmuon.DataSource = dtTinhTrang;
            cbbtinhtrangmuon.DisplayMember = "Text";
            cbbtinhtrangmuon.ValueMember = "Text";
            cbbtinhtrangmuon.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void LoadBanSaoSach(ComboBox cboTenSach, ComboBox cboBanSao)
        {
            if (cboTenSach.SelectedValue == null) return;

            string maDS = cboTenSach.SelectedValue.ToString();
            string query = $"SELECT MaBs FROM BanSaoSach WHERE MaDS = '{maDS}' AND Tinhtrang = N'Có sẵn'";

            try
            {
                DataTable dt = kn.ExcuteQuery1(query);
                cboBanSao.DataSource = dt;
                cboBanSao.DisplayMember = "MaBs";
                cboBanSao.ValueMember = "MaBs";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp bản sao sách: " + ex.Message);
            }
        }
     


        void loaddataPM(string maPMFocus = null)
        {
            _isBinding = true; // Bắt đầu load, chặn sự kiện lung tung

            try
            {
                dtpm = kn.ExecuteSPQuery("sp_GetAllPhieuMuon", null);
                bds.DataSource = dtpm;
                dgvpm.DataSource = bds;

                // NẾU LÀ LẦN ĐẦU TIÊN (chưa có binding), thì mới gọi BindingPM
                if (txtmapm.DataBindings.Count == 0)
                {
                    BindingPM();
                    DoiTenCotPM();
                }

                if (!string.IsNullOrEmpty(maPMFocus))
                {
                    int idx = bds.Find("MaPM", maPMFocus);
                    if (idx >= 0)
                    {
                        bds.Position = idx;
                        _currentMaPM = maPMFocus;
                    }
                }

                // Nếu grid có dữ liệu, load chi tiết dòng đầu tiên để đồng bộ
                if (bds.Count > 0 && bds.Current is DataRowView row)
                {
                    string maPM = row["MaPM"].ToString();
                    if (maPM != _currentMaPM)
                    {
                        _currentMaPM = maPM;
                        loadctpm(maPM);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
            finally
            {
                _isBinding = false; // Load xong, trả lại trạng thái bình thường
            }
        }



        private void Bdsctpm_PositionChanged(object sender, EventArgs e)
        {
            try
            {
                UpdateDetailFormat();
            }
            catch { }
        }



        private void FrmPhieuMuon_Load(object sender, EventArgs e)
        {
            if (HomeForm.CheckQuyen("MT_XEM") == false)
            {
                this.Close();
                return;
            }

            dtpnmuon.MaxDate = DateTimePicker.MaximumDateTime;
            InitCombos();
            loaddataPM();
            DoiTenCotPM();
            BindingPM();
            bdsctpm.PositionChanged += Bdsctpm_PositionChanged;
            SetState_View();

        }



        private void btnsua_Click(object sender, EventArgs e)
        {

        }




        private string TaoMaPhieuMuonMoi()
        {
            // 1. Tạo prefix theo ngày hiện tại
            string prefix = "PM" + DateTime.Now.ToString("yyMMdd");
            // VD: PM251114

            // 2. Truy vấn các mã phiếu trong ngày này
            string query = $@"
            SELECT MaPM 
            FROM PhieuMuon 
            WHERE MaPM LIKE '{prefix}%'
            ORDER BY MaPM DESC";

            DataTable dt = kn.ExcuteQuery1(query);

            int stt = 1; // Mặc định nếu chưa có phiếu nào trong ngày

            if (dt.Rows.Count > 0)
            {
                string maCu = dt.Rows[0][0].ToString();  // Lấy mã lớn nhất ngày

                // Lấy 2 số cuối XX
                string soThuTuStr = maCu.Substring(prefix.Length);

                if (int.TryParse(soThuTuStr, out int soCu))
                {
                    stt = soCu + 1; // Tăng số thứ tự
                }
            }

            // 3. Ghép mã phiếu mới: PMyyMMddXX
            string maMoi = prefix + stt.ToString("D2"); // zero-padding 2 chữ số

            return maMoi;
        }


        private void btnlap_Click(object sender, EventArgs e)
        {
           
            bds.SuspendBinding();

            cbbdocgia.Enabled = true;

            txtmapm.Text = TaoMaPhieuMuonMoi();
            txtmatt.Text = HomeForm.matt;
            txtslm.Text = "0";

            cbbdocgia.SelectedIndex = -1;
            cbbtensach1.SelectedIndex = -1;
            cbbbss1.SelectedIndex = -1;

            dtpnmuon.Value = DateTime.Today;

            dtctpm?.Clear();
            dgvctmt.DataSource = null;
            
            cbbdocgia.Focus();
            SetState_Clear();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
              //  nbsngh.DataBindings.Clear();

                if (dgvctmt.CurrentRow == null || bdsctpm.Current == null)
                {
                    MessageBox.Show("Vui lòng chọn dòng cần gia hạn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maPM = txtmapm.Text.Trim();
                string maBanSao = dgvctmt.CurrentRow.Cells["MaBS"].Value?.ToString();
                string tinhTrang = dgvctmt.CurrentRow.Cells["TinhTrangMuon"].Value?.ToString();
                int soNgay = (int)nbsngh.Value;

                if (string.IsNullOrEmpty(maPM) || string.IsNullOrEmpty(maBanSao))
                {
                    MessageBox.Show("Thiếu thông tin mã phiếu mượn hoặc mã bản sao.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ✅ Lấy dữ liệu gốc không bị ảnh hưởng bởi nbsngh.Value
                DataRowView rowView = (DataRowView)bdsctpm.Current;
                int soNgayDaGiaHan = rowView["SoNgayGiaHan"] != DBNull.Value ? Convert.ToInt32(rowView["SoNgayGiaHan"]) : 0;

                if (soNgayDaGiaHan > 0)
                {
                    MessageBox.Show("Bản ghi này đã được gia hạn rồi. Mỗi sách chỉ được gia hạn 1 lần!", "Không thể gia hạn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (tinhTrang != "Đang mượn")
                {
                    MessageBox.Show("Sách đã được trả – không thể gia hạn!", "Không thể gia hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (soNgay > _maxExtend)
                {
                    MessageBox.Show($"Loại độc giả này chỉ được gia hạn tối đa {_maxExtend} ngày!",
                                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = $@"
                UPDATE ChiTietMuonTra
                SET HanTra = DATEADD(DAY, {soNgay}, HanTra), SoNgayGiaHan = {soNgay}
                WHERE MaPM = '{maPM}' AND MaBS = '{maBanSao}'";

                int kq = kn.ExcuteNonQuery1(sql);
                if (kq > 0)
                {
                    loadctpm(maPM); // Load lại dữ liệu sau khi cập nhật
                    if (dgvctmt.CurrentRow != null && dgvctmt.CurrentRow.Cells["HanTra"].Value != DBNull.Value)
                    {
                        DateTime hanTraMoi = Convert.ToDateTime(dgvctmt.CurrentRow.Cells["HanTra"].Value);
                        string thongBao = $"🎉 Gia hạn thành công!\n\n📚 Mã bản sao: {maBanSao}\n📅 Hạn trả mới: {hanTraMoi:dddd, dd/MM/yyyy}";
                        string logInfo = $"{maPM} - {maBanSao} (+{soNgay} ngày)";
                        Logger.GhiNhatKy("EXTEND", "ChiTietMuonTra", logInfo);
                        MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Gia hạn thành công, nhưng không thể hiển thị hạn trả mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật dữ liệu. Vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gia hạn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }









        private void btnxoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn phiếu chưa
            if (dgvpm.CurrentRow == null || dgvpm.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy thông tin từ dòng đang chọn (Dùng Cells[tên cột] cho an toàn)
            // Lưu ý: Đảm bảo tên cột "MaPM" đúng với DataPropertyName trong thiết kế
            string maPM = dgvpm.CurrentRow.Cells["MaPM"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(maPM))
            {
                MessageBox.Show("Không xác định được mã phiếu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Hỏi xác nhận
            if (MessageBox.Show($"Bạn có chắc muốn xóa phiếu mượn [{maPM}]?\nLưu ý: Chỉ xóa được phiếu chưa có sách.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                // --- QUAN TRỌNG: Tạm dừng Binding để tránh lỗi IndexOutOfRange ---
                bds.SuspendBinding();

                using (SqlConnection conn = kn.GetConnection())
                {
                    // --- SỬA LỖI 1: Mở kết nối trước khi bắt đầu Transaction ---
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // A. Kiểm tra phiếu có chi tiết không (Sách mượn)
                            string sqlCheck = "SELECT COUNT(*) FROM ChiTietMuonTra WHERE MaPM = @MaPM";
                            SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran);
                            cmdCheck.Parameters.AddWithValue("@MaPM", maPM);

                            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                            if (count > 0)
                            {
                                tran.Rollback();
                                MessageBox.Show($"Phiếu này đang có {count} đầu sách.\nVui lòng xóa sách trong phiếu trước khi xóa phiếu!",
                                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // B. Kiểm tra phiếu phạt (nếu cần)
                            // ... (Code kiểm tra phiếu phạt tương tự nếu muốn)

                            // C. Thực hiện xóa Phiếu Mượn
                            string sqlDelete = "DELETE FROM PhieuMuon WHERE MaPM = @MaPM";
                            SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn, tran);
                            cmdDelete.Parameters.AddWithValue("@MaPM", maPM);

                            int rows = cmdDelete.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                tran.Commit(); // Xác nhận xóa
                                MessageBox.Show("Xóa phiếu mượn thành công!", "Thông báo");

                                Logger.GhiNhatKy("DELETE", "PhieuMuon", maPM);
                                txtmapm.Clear(); // Hoặc txtmapm
                                txtmatt.Clear();
                                cbbdocgia.SelectedIndex = -1;
                            }
                            else
                            {
                                tran.Rollback();
                                MessageBox.Show("Phiếu mượn không tồn tại hoặc đã bị xóa bởi người khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            throw ex; // Ném ra catch bên ngoài
                        }
                    }
                }

                // 3. Load lại dữ liệu sau khi xóa thành công
                loaddataPM();

                // Xóa trắng lưới chi tiết vì phiếu đã mất
                dtctpm?.Clear();
                dgvctmt.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // --- QUAN TRỌNG: Mở lại Binding ---
                bds.ResumeBinding();
            }
        }

        private void btnsua_Click_1(object sender, EventArgs e)
        {
            string a = dgvpm.CurrentRow.Cells[0].Value.ToString();
            string b = dgvpm.CurrentRow.Cells[1].Value.ToString();
            string c = dgvpm.CurrentRow.Cells[3].Value.ToString();
            string d = dgvpm.CurrentRow.Cells[4].Value.ToString();
            string capnhat = @"Update chitietmuontra
                    set ngaytra ='" + c + "', ghichu = N'" + d + "' where MaPM = '" + a + "' and masach ='" + b + "'";
            kn.ExcuteNonQuery1(capnhat);
            MessageBox.Show("Sửa thành công!");
            loaddataPM();
        }
        private void dgvpm_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Hủy bỏ lỗi, không cho hiện thông báo mặc định của hệ thống
            e.Cancel = true;
        }

        void loadctpm(string mapm)
        {

            // 1. Lấy dữ liệu (Giữ nguyên)
            Dictionary<string, object> parameters = new Dictionary<string, object>
        { { "@MaDS", mapm } }; // Lưu ý: check lại parameter name trong SP của bạn
            SqlParameter paramMaDS = new SqlParameter("@MaPM", mapm);

            dtctpm = kn.ExecuteSPQuery("get_ChiTietMuonTra", paramMaDS);

            // 2. Gán vào BindingSource (Giữ nguyên)
            bdsctpm.DataSource = dtctpm;
            dgvctmt.DataSource = bdsctpm;

            // 3. Định dạng cột (Giữ nguyên)
            DoiTenCotCTPM();

            // 4. Kích hoạt cập nhật dữ liệu lên textbox (MỚI)
            if (bdsctpm.Count > 0)
            {
              
                UpdateDetailFormat();
            }
            else
            {
                ClearDetailControl(); // Hàm xóa trắng nếu không có dữ liệu
            }
        }

        private void UpdateDetailFormat()
        {
            if (bdsctpm.Current is DataRowView row)
            {
                _isBinding = true; // KHÓA SỰ KIỆN

                try
                {
                    // 2. Gán Tên Sách
                    if (row["TenDS"] != DBNull.Value)
                        cbbtensach1.Text = row["TenDS"].ToString();

                    LoadBanSaoSach(cbbtensach1, cbbbss1);



                    if (row["MaBs"] != DBNull.Value)
                        cbbbss1.SelectedValue = row["MaBs"].ToString();

                   

                    // 3. Gán Tình Trạng
                    if (row["TinhTrangMuon"] != DBNull.Value)
                        cbbtinhtrangmuon.Text = row["TinhTrangMuon"].ToString();

                    // ... Giữ nguyên các phần gán Ngày/Số ...
                    nbsngh.Value = (row["SoNgayGiaHan"] != DBNull.Value) ? Convert.ToInt32(row["SoNgayGiaHan"]) : 0;

                    if (row["HanTra"] != DBNull.Value)
                        dtphantra.Value = Convert.ToDateTime(row["HanTra"]);

                    if (row["NgayTraThucTe"] == DBNull.Value || string.IsNullOrWhiteSpace(row["NgayTraThucTe"].ToString()))
                    {
                        dtpntra.CustomFormat = " ";
                        dtpntra.Format = DateTimePickerFormat.Custom;
                    }
                    else
                    {
                        dtpntra.Format = DateTimePickerFormat.Short;
                        dtpntra.Value = Convert.ToDateTime(row["NgayTraThucTe"]);
                    }
                }
                finally
                {
                    _isBinding = false; // MỞ KHÓA SỰ KIỆN
                }
            }
        }

        private void ClearDetailControl()
        {
            cbbbss1.SelectedIndex = -1;
            cbbtensach1.SelectedIndex = -1;
            cbbtinhtrangmuon.SelectedIndex = -1;
            nbsngh.Value = 0;
            dtphantra.Value = DateTime.Now;
            dtpntra.CustomFormat = " ";
            dtpntra.Format = DateTimePickerFormat.Custom;
        }

        private string _currentMaPM = "";
        private void dgvpm_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvpm.CurrentRow == null) return;

            string maPM = dgvpm.Rows[e.RowIndex].Cells["MaPM"].Value.ToString();

            // KIỂM TRA QUAN TRỌNG: Nếu đang chọn phiếu này rồi thì KHÔNG làm gì cả
            if (maPM == _currentMaPM) return;

            _currentMaPM = maPM; 
            loadctpm(maPM);      

        }

        private void cbbtensach1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // QUAN TRỌNG: Nếu đang là do code chạy (Binding/Load) thì return ngay, không Query DB
            if (_isBinding) return;

            LoadBanSaoSach(cbbtensach1, cbbbss1);
        }

        //Insert chi tiết mượn trả

        private int _maxBooks = 3;
        private int _maxDays = 14;
        private int _maxExtend = 7;


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string maPM = txtmapm.Text.Trim();
                string maBanSao = cbbbss1.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(maPM) || string.IsNullOrEmpty(maBanSao))
                {
                    MessageBox.Show("Vui lòng chọn bản sao sách để mượn!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra số lượng sách đã mượn cho phiếu này
                string queryDem = $"SELECT COUNT(*) FROM ChiTietMuonTra WHERE MaPM = '{maPM}'";
                int count = Convert.ToInt32(kn.ExecuteScalar1(queryDem));

                if (count >= _maxBooks)
                {
                    MessageBox.Show($"Độc giả chỉ được mượn tối đa {_maxBooks} cuốn!",
                                    "Giới hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                DateTime ngayMuon = dtpnmuon.Value;
                DateTime hanTra = dtpnmuon.Value.AddDays(_maxDays);

                // Lấy số ngày gia hạn (mặc định là 0 nếu không chọn)
                int soNgayGiaHan = Convert.ToInt32(nbsngh.Value);

                // Thêm vào bảng ChiTietMuonTra (trigger sẽ tự cập nhật số lượng)
                string insert = $"INSERT INTO ChiTietMuonTra (MaPM, MaBs, HanTra, SoNgayGiaHan, TinhTrangMuon) " +
                                $"VALUES ('{maPM}', '{maBanSao}', '{hanTra:yyyy-MM-dd}', {soNgayGiaHan}, N'Đang mượn')";
                kn.ExcuteNonQuery1(insert);
                string logInfo = $"{maPM} - {maBanSao}";
                Logger.GhiNhatKy("INSERT_DETAIL", "ChiTietMuonTra", logInfo);
                loadctpm(maPM);

                MessageBox.Show("Thêm chi tiết phiếu mượn thành công!");

              
                cbbtensach1.SelectedIndex = -1;
                cbbbss1.SelectedIndex = -1;
                nbsngh.Value = 0;   

                cbbtensach1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm chi tiết phiếu mượn: " + ex.Message);
            }
        }

        private void btnlappp_Click(object sender, EventArgs e)
        {

        }
      

        private void dgvctmt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvpm.CurrentRow == null) return;

            string maPM = dgvpm.CurrentRow.Cells["MaPM"].Value.ToString();
            loadctpm(maPM); // Gọi lại load chi tiết mượn
        }

        private void cbbreload_Click(object sender, EventArgs e)
        {

            // 1. Hủy mọi chỉnh sửa dang dở
            bds.CancelEdit();
            bdsctpm.CancelEdit();

            // 2. MỞ LẠI BINDING nếu lúc trước đã SuspendBinding()
            bds.ResumeBinding();
            bdsctpm.ResumeBinding();

            // 3. Load lại dữ liệu phiếu mượn để quay về trạng thái ban đầu
            if (!string.IsNullOrEmpty(_currentMaPM))
                loaddataPM(_currentMaPM);   // quay về phiếu đang focus
            else
                loaddataPM();               // load toàn bộ, mặc định phiếu đầu

            // 4. Về lại trạng thái VIEW
            SetState_View();

            // 5. Cập nhật lại UI nút
            btnxoa.Enabled = true;
            btnreload.Visible = false;
            btnclear.Visible = true;
            btnthemphieu.Visible = false;
            
        }



        private bool KiemTraDieuKienMuon(string maDG, out string lyDo)
        {
            lyDo = "";

            // 1. Kiểm tra mượn quá hạn
            string sqlTreHan = @"
        SELECT COUNT(*)
        FROM ChiTietMuonTra CT
        JOIN PhieuMuon PM ON CT.MaPM = PM.MaPM
        WHERE PM.MaDG = '" + maDG + @"'
          AND CT.TinhTrangMuon = N'Đang mượn'
          AND CT.HanTra < CAST(GETDATE() AS DATE)";

            int treHan = Convert.ToInt32(kn.ExecuteScalar1(sqlTreHan));
            if (treHan > 0)
                lyDo += "- Độc giả đang mượn sách quá hạn.\n";

            // 2. Kiểm tra phạt chưa thanh toán
            string sqlPhat = @"
        SELECT COUNT(*)
        FROM PhieuPhat P
        JOIN PhieuMuon PM ON PM.MaPM = P.MaPM
        WHERE PM.MaDG = '" + maDG + @"'
          AND P.TrangThaiThanhToan = 0";

            int phat = Convert.ToInt32(kn.ExecuteScalar1(sqlPhat));
            if (phat > 0)
                lyDo += "- Độc giả có phiếu phạt chưa thanh toán.\n";

            // 3. Kiểm tra thẻ hết hạn
            string sqlHSD = $"SELECT HSD FROM DocGia WHERE MaDG = '{maDG}'";
            object hsdObj = kn.ExecuteScalar1(sqlHSD);

            if (hsdObj != null && DateTime.TryParse(hsdObj.ToString(), out DateTime hsd))
            {
                if (hsd < DateTime.Today)
                    lyDo += "- Thẻ độc giả đã hết hạn.\n";
            }

            return lyDo == "";
        }


        private void btnthemphieu_Click_1(object sender, EventArgs e)
        {

            try
            {

                // --- TRƯỜNG HỢP 1: ĐANG SỬA (UPDATE) ---
                if (isEditingPhieu)
                {
                    if (!HomeForm.CheckQuyen("MT_SUA")) return;
                    string maPM = txtmapm.Text.Trim();
                    DateTime ngayMuonMoi = dtpnmuon.Value;

                    // Validate: Ngày mượn không được lớn hơn hôm nay
                    if (ngayMuonMoi > DateTime.Today)
                    {
                        MessageBox.Show("Ngày mượn không được lớn hơn ngày hiện tại!", "Lỗi");
                        return;
                    }

                    // Gọi SQL Update
                    string sqlUpdate = $"UPDATE PhieuMuon SET NgayMuon = '{ngayMuonMoi:yyyy-MM-dd}' WHERE MaPM = '{maPM}'";
                    kn.ExcuteNonQuery1(sqlUpdate);
                    Logger.GhiNhatKy("UPDATE", "PhieuMuon", txtmapm.Text.Trim());
                    MessageBox.Show("Cập nhật ngày mượn thành công!", "Thông báo");

                  
                  
                    SetState_View();
                    btnclear.Visible = true;
                    btnreload.Visible = false;
                    btnthemphieu.Visible = false;   
                    // Load lại dữ liệu
                    loaddataPM(maPM);
                }
                else
                {
                    if (!HomeForm.CheckQuyen("MT_THEM")) return;
                    string maPM = txtmapm.Text.Trim();
                    string maDG = cbbdocgia.Text.Trim();
                    string maTT = txtmatt.Text.Trim();
                    DateTime ngayMuon = dtpnmuon.Value;

                    if (string.IsNullOrWhiteSpace(maDG))
                    {
                        MessageBox.Show("Vui lòng chọn độc giả!");
                        return;
                    }

                    // kiểm tra điều kiện
                    if (!KiemTraDieuKienMuon(maDG, out string lyDo))
                    {
                        MessageBox.Show("Độc giả KHÔNG đủ điều kiện:\n" + lyDo);
                        bds.ResumeBinding();
                        bdsctpm.ResumeBinding();
                        loaddataPM(_currentMaPM);
                        SetState_View();
                        return;
                    }


                    SetState_AddingBook();
                    var parameters = new Dictionary<string, object>()
        {
            { "@MaPM", maPM },
            { "@MaDG", maDG },
            { "@MaTT", maTT },
            { "@NgayMuon", ngayMuon },
            { "@SoLuongMuon", 0 }
        };

                    kn.ExecuteSPNonQuery("sp_CreatePhieuMuon", parameters);
                    Logger.GhiNhatKy("INSERT", "PhieuMuon", txtmapm.Text.Trim());
                    MessageBox.Show("Tạo phiếu thành công! Hãy thêm sách.");
                    SetState_AddingBook();
                    nbsngh.Value = 0;
                    cbbtensach1.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btntra_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvctmt.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn bản ghi cần trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy giá trị ngày trả
                object ngayTraObj = dgvctmt.CurrentRow.Cells["NgayTraThucTe"].Value;

                if (ngayTraObj != null && ngayTraObj != DBNull.Value)
                {
                    MessageBox.Show("Sách này đã được trả trước đó!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Lấy thông tin cần thiết
                string maPM = txtmapm.Text.Trim();
                string maBanSao = dgvctmt.CurrentRow.Cells["MaBS"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(maBanSao))
                {
                    MessageBox.Show("Không xác định được mã bản sao để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật ngày trả là hôm nay
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                string sql = $@"
                    UPDATE ChiTietMuonTra
                    SET NgayTraThucTe = '{today}'
                    WHERE MaPM = '{maPM}' AND MaBs = '{maBanSao}'";

                int result = kn.ExcuteNonQuery1(sql);

                if (result > 0)
                {
                    string logInfo = $"{maPM} - {maBanSao}";
                    Logger.GhiNhatKy("RETURN", "ChiTietMuonTra", logInfo);
                    loadctpm(maPM); 
                    MessageBox.Show("Trả sách thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bản ghi để cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi trả sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvctmt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnfilter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbblocpm.Text))
            {
                MessageBox.Show("Vui lòng chọn tiêu chí lọc phiếu mượn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedFilter = cbblocpm.Text.Trim();
            string sql = "";
            string message = "";

            switch (selectedFilter)
            {
                case "Đang mượn":
                    sql = @"SELECT *
								FROM PhieuMuon
								WHERE MAPM IN (
								select  DISTINCT MaPM
								from ChiTietMuonTra
								where TinhTrangMuon = N'Đang mượn')";
                    message = "Đã lọc các phiếu đang được mượn.";
                    break;

                case "Đã trả đầy đủ":
                    sql = @"	SELECT *
								FROM PhieuMuon
								WHERE MAPM NOT IN (
								select  DISTINCT MaPM
								from ChiTietMuonTra
								where TinhTrangMuon = N'Đang mượn')";
                    message = "Đã lọc các phiếu đã trả đầy đủ.";
                    break;

                case "Trễ hạn":
                    sql = @"SELECT *
								FROM PhieuMuon
								WHERE MAPM IN
								(SELECT distinct MaPM
								FROM ChiTietMuonTra
								WHERE (HANTRA < CAST(GETDATE() AS DATE) and NgayTraThucTe is null) OR NgayTraThucTe > HanTra)";
                    message = "Đã lọc các phiếu bị trễ hạn trả.";
                    break;

                default:
                    MessageBox.Show("Tiêu chí lọc không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            try
            {
                DataTable dt = kn.ExcuteQuery1(sql);

                // CHỈ CẦN GÁN LẠI DATASOURCE, KHÔNG CẦN GỌI BindingPM() LẠI
                dtpm = dt;
                bds.DataSource = dtpm;

                // BindingSource tự động cập nhật lên Grid và Textbox
                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbdocgia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbdocgia.SelectedValue == null)
                return;

            string maDG = cbbdocgia.SelectedValue.ToString();

            // Lấy loại độc giả
            string sqlLoai = $@"SELECT MaLoaiDG FROM DocGia WHERE MaDG = '{maDG}'";
            string maLoaiDG = kn.ExecuteScalar1(sqlLoai)?.ToString();

            if (string.IsNullOrEmpty(maLoaiDG))
                return;

            // Lấy thông số từ bảng ThongSoLND
            string sqlRule = $@"
                SELECT TGMuonToida_Ngay, SoSachToiDa, SoLanGiaHan
                FROM ThongSoLND
                WHERE MaLoaiDG = '{maLoaiDG}'";

            DataTable rule = kn.ExcuteQuery1(sqlRule);

            if (rule.Rows.Count > 0)
            {
                DataRow r = rule.Rows[0];

                _maxBooks = Convert.ToInt32(r["SoSachToiDa"]);
                _maxDays = Convert.ToInt32(r["TGMuonToida_Ngay"]);
                _maxExtend = Convert.ToInt32(r["SoLanGiaHan"]);
            }
        }
        private bool isEditingPhieu = false;
        private void btnktradk_Click(object sender, EventArgs e)
        {

            if (!HomeForm.CheckQuyen("MT_SUA")) return;

            if (string.IsNullOrEmpty(txtmapm.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần sửa ngày!", "Thông báo");
                return;
            }

            isEditingPhieu = true;

            // Cấu hình giao diện SỬA
            // 1. Ẩn các nút xem
            btnclear.Visible = false;
            btnxoa.Visible = false;
            btnktradk.Visible = false;

            // 2. Hiện nút Lưu và Hủy
            btnthemphieu.Text = "Lưu Ngày Mới";
            btnthemphieu.Visible = true;
            btnthemphieu.Enabled = true;

            btnreload.Visible = true;
            btnreload.Enabled = true;

            // 3. Mở khóa control cần sửa
            dtpnmuon.Enabled = true;
            cbbdocgia.Enabled = false; // Vẫn khóa độc giả

            MessageBox.Show("Đã vào chế độ sửa ngày mượn.", "Thông báo");

        }

        private void btnxoact_Click(object sender, EventArgs e)
        {


            // 1. Kiểm tra chọn dòng
            if (dgvctmt.CurrentRow == null || dgvctmt.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy thông tin
            string maPM = txtmapm.Text.Trim();
            string maBanSao = dgvctmt.CurrentRow.Cells["MaBs"].Value?.ToString();
            string tenSach = dgvctmt.CurrentRow.Cells["TenDS"].Value?.ToString(); // Lấy tên sách cho thân thiện
            string tinhTrangMuon = dgvctmt.CurrentRow.Cells["TinhTrangMuon"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(maPM) || string.IsNullOrWhiteSpace(maBanSao))
            {
                MessageBox.Show("Thiếu thông tin mã phiếu hoặc mã sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Cảnh báo người dùng (UX)
            string msg = $"Bạn có chắc muốn xóa sách [{tenSach}] ({maBanSao}) khỏi phiếu này?";

            if (string.Equals(tinhTrangMuon, "Đang mượn", StringComparison.OrdinalIgnoreCase))
            {
                msg += "\n\nℹ Sách đang ở trạng thái 'Đang mượn'.\nSau khi xóa, hệ thống sẽ cập nhật lại sách trong kho là 'Có sẵn'.\n(Dùng trong trường hợp quét nhầm sách).";
            }
            else
            {
                msg += "\n\n⚠ CẢNH BÁO: Sách này đã trả/hoàn tất. Việc xóa sẽ làm mất lịch sử giao dịch.";
            }

            if (MessageBox.Show(msg, "Xác nhận xóa chi tiết", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

          
            try
            {
                Dictionary<string, object> p = new Dictionary<string, object>();
                p.Add("@MaPM", maPM);
                p.Add("@MaBS", maBanSao);

                // Gọi SP chúng ta vừa viết
                kn.ExecuteSPNonQuery("sp_XoaChiTietMuonTra_Safe", p);

                // 5. Thành công
                MessageBox.Show("Đã xóa sách khỏi phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string logInfo = $"{maPM} - {maBanSao}";
                Logger.GhiNhatKy("DELETE_DETAIL", "ChiTietMuonTra", logInfo);
                // Reload lại dữ liệu
                loadctpm(maPM); // Load lại lưới chi tiết
                loaddataPM();   // Load lại danh sách phiếu (để cập nhật số lượng tổng)
            }
            catch (SqlException sqlEx)
            {
                // Bắt các lỗi nghiệp vụ từ RAISERROR trong SQL (Phạt, Quá hạn...)
                MessageBox.Show(sqlEx.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnhoanthanhthem_Click(object sender, EventArgs e)
        {
            string maPM = txtmapm.Text.Trim();

            bds.ResumeBinding();

            loaddataPM(maPM);
            bds.ResetBindings(false);

            MessageBox.Show("Hoàn thành thêm sách!");

            SetState_View();
            btnclear.Visible = true;
        }

        private void cbblocpm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Nếu datasource chưa được gán hoặc chưa có dữ liệu thì thoát
                if (bds.DataSource == null) return;

                string selectedFilter = cbblocpm.Text.Trim();

                // Nếu chọn "Tất cả" hoặc rỗng -> Hủy lọc
                if (string.IsNullOrWhiteSpace(selectedFilter) || selectedFilter == "Tất cả")
                {
                    bds.RemoveFilter();
                }
                else
                {
                    // Lọc trực tiếp trên RAM dựa vào cột TrangThaiFilter vừa thêm trong SP
                    // Cú pháp: [Tên Cột] = 'Giá trị'
                    bds.Filter = $"TrangThaiFilter = '{selectedFilter}'";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc: " + ex.Message);
            }
        }
    }
}
