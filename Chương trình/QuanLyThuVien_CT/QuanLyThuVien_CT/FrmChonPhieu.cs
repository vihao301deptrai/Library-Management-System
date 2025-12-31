using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmChonPhieu : Form
    {
        // Khởi tạo lớp kết nối
        KetNoi kn = new KetNoi();

        // Property trả về kết quả
        public string MaPM_Chon { get; set; }
        public string MaBS_Chon { get; set; }

        public FrmChonPhieu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent; // Hiện giữa form cha
        }

        private void FrmChonPhieu_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                // Gọi SP lấy danh sách
                DataTable dt = kn.ExecuteSPQuery("sp_GetDanhSachDePhat", null);
                dgvDanhSach.DataSource = dt;

                // Setup giao diện GridView
                SetupGridView();

                // Nếu có dữ liệu, chọn dòng đầu tiên và binding lên textbox
                if (dgvDanhSach.Rows.Count > 0)
                {
                    BindingControl(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            if (dgvDanhSach.Rows.Count > 0)
            {
                // Đổi tên cột tiếng Việt
                if (dgvDanhSach.Columns.Contains("MaPM")) dgvDanhSach.Columns["MaPM"].HeaderText = "Mã PM";
                if (dgvDanhSach.Columns.Contains("MaBS")) dgvDanhSach.Columns["MaBS"].HeaderText = "Mã Sách";
                if (dgvDanhSach.Columns.Contains("TenDS")) dgvDanhSach.Columns["TenDS"].HeaderText = "Tên Sách";
                if (dgvDanhSach.Columns.Contains("HoTen")) dgvDanhSach.Columns["HoTen"].HeaderText = "Độc Giả";
                if (dgvDanhSach.Columns.Contains("NgayMuon")) dgvDanhSach.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                if (dgvDanhSach.Columns.Contains("HanTra")) dgvDanhSach.Columns["HanTra"].HeaderText = "Hạn Trả";
                if (dgvDanhSach.Columns.Contains("TinhTrangMuon")) dgvDanhSach.Columns["TinhTrangMuon"].HeaderText = "Tình trạng mượn";

                // Ẩn cột không cần thiết (nếu có)
                if (dgvDanhSach.Columns.Contains("MaDG")) dgvDanhSach.Columns["MaDG"].Visible = false;
                if (dgvDanhSach.Columns.Contains("Barcode")) dgvDanhSach.Columns["Barcode"].Visible = false;

                dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // Hàm Binding dữ liệu từ dòng được chọn lên Panel chi tiết bên phải
        private void BindingControl(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < dgvDanhSach.Rows.Count)
            {
                DataGridViewRow row = dgvDanhSach.Rows[rowIndex];

                // Gán dữ liệu vào các TextBox (Kiểm tra null an toàn)
                txtMaPM.Text = row.Cells["MaPM"].Value?.ToString() ?? "";
                txtMaBS.Text = row.Cells["MaBS"].Value?.ToString() ?? "";

                if (dgvDanhSach.Columns.Contains("TenDS"))
                    txtTenSach.Text = row.Cells["TenDS"].Value?.ToString() ?? "";

                if (dgvDanhSach.Columns.Contains("HoTen"))
                    txtDocGia.Text = row.Cells["HoTen"].Value?.ToString() ?? "";

                if (dgvDanhSach.Columns.Contains("HoTen"))
                    txtDocGia.Text = row.Cells["HoTen"].Value?.ToString() ?? "";

                if (dgvDanhSach.Columns.Contains("TinhTrangMuon"))
                    txtNgayMuon.Text = row.Cells["TinhTrangMuon"].Value?.ToString() ?? "";

            
                
            }
        }

        // Sự kiện khi click vào dòng -> Binding dữ liệu
        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BindingControl(e.RowIndex);
            }
        }

        // Tìm kiếm nhanh
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDanhSach.DataSource is DataTable dt)
                {
                    string keyword = txtTimKiem.Text.Trim();
                    string filter = $"HoTen LIKE '%{keyword}%' OR TenDS LIKE '%{keyword}%' OR MaPM LIKE '%{keyword}%'";
                    dt.DefaultView.RowFilter = filter;
                }
            }
            catch { }
        }
            

        private void ChonVaDong()
        {
            if (dgvDanhSach.CurrentRow != null)
            {
                MaPM_Chon = dgvDanhSach.CurrentRow.Cells["MaPM"].Value.ToString();
                MaBS_Chon = dgvDanhSach.CurrentRow.Cells["MaBS"].Value.ToString();

                this.DialogResult = DialogResult.OK; // Báo OK cho form cha
                this.Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            ChonVaDong();
        }

        private void dgvDanhSach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ChonVaDong();
            }
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

      
    }
}