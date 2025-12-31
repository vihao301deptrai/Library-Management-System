using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien_CT
{
    public partial class FrmThemDS : Form
    {
        public FrmThemDS()
        {
            InitializeComponent();
        }
        KetNoi kn = new KetNoi();

        // Biến này để truyền Mã Sách vừa tạo về cho Form Kho
        public string MaSachMoi { get; set; } = "";
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void LoadCombos()
        {
            // Tác giả
            DataTable dtTG = kn.ExcuteQuery1("SELECT MaTG, TenTG FROM TacGia");
            NapDataCombo(cbbtg, dtTG, "MaTG", "TenTG");

            // Chuyên ngành
            DataTable dtCN = kn.ExcuteQuery1("SELECT MaCN, TenCN FROM ChuyenNganh");
            NapDataCombo(cbbcn, dtCN, "MaCN", "TenCN");

            // NXB
            DataTable dtNXB = kn.ExcuteQuery1("SELECT MaNXB, TenNXB FROM NXB");
            NapDataCombo(cbbnxb, dtNXB, "MaNXB", "TenNXB");

            // Ngôn ngữ
            DataTable dtNN = kn.ExcuteQuery1("SELECT MaNN, TenNN FROM NgonNgu");
            NapDataCombo(cbbnn, dtNN, "MaNN", "TenNN");
        }

        private void NapDataCombo(ComboBox cbb, DataTable dt, string val, string disp)
        {
            cbb.DataSource = dt;
            cbb.ValueMember = val;
            cbb.DisplayMember = disp;
            cbb.SelectedIndex = -1; // Không chọn gì cả
        }
        private bool ValidateInput()
        {
            // 1. Kiểm tra rỗng các trường bắt buộc
            if (string.IsNullOrWhiteSpace(txttens.Text)) { MessageBox.Show("Chưa nhập Tên sách"); txttens.Focus(); return false; }
            if (cbbcn.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Chuyên ngành"); cbbcn.Focus(); return false; }
            if (cbbtg.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Tác giả"); cbbtg.Focus(); return false; }
            if (cbbnxb.SelectedIndex == -1) { MessageBox.Show("Chưa chọn NXB"); cbbnxb.Focus(); return false; }
            if (cbbnn.SelectedIndex == -1) { MessageBox.Show("Chưa chọn Ngôn ngữ"); cbbnn.Focus(); return false; }

            // 2. Kiểm tra Số trang (Int, > 0)
            if (!int.TryParse(txtst.Text, out int soTrang) || soTrang <= 0)
            {
                MessageBox.Show("Số trang phải là số nguyên lớn hơn 0!");
                txtst.Focus();
                return false;
            }

            // 3. Kiểm tra Kích thước (dạng nn x nn hoặc nnxnn)
            // Regex giải thích: ^\d+ (số ở đầu) \s* (khoảng trắng tùy ý) x (chữ x) \s* (khoảng trắng tùy ý) \d+ (số ở cuối)
            string patternSize = @"^\d+\s*x\s*\d+$";
            if (!Regex.IsMatch(txtkt.Text.Trim().ToLower(), patternSize))
            {
                MessageBox.Show("Kích thước phải có dạng '14x20' hoặc '14 x 20'!");
                txtkt.Focus();
                return false;
            }

            // 4. Kiểm tra ISBN (Đủ 13 số, không chữ)
            string patternISBN = @"^\d{13}$";
            if (!Regex.IsMatch(txtisbn.Text.Trim(), patternISBN))
            {
                MessageBox.Show("ISBN phải đúng đủ 13 chữ số và không chứa ký tự lạ!");
                txtisbn.Focus();
                return false;
            }

            return true;
        }


        private string SinhMaTuDong()
        {
            // Lấy 2 số cuối của năm hiện tại (Ví dụ 2025 -> 25)
            string namHienTai = DateTime.Now.ToString("yy");
            string prefix = $"B{namHienTai}"; // Tiền tố: B-25-

            // Query lấy mã lớn nhất hiện tại có tiền tố này
            string sql = $"SELECT TOP 1 MaDS FROM DauSach WHERE MaDS LIKE '{prefix}%' ORDER BY MaDS DESC";
            DataTable dt = kn.ExcuteQuery1(sql);

            if (dt.Rows.Count > 0)
            {
                string maCu = dt.Rows[0][0].ToString(); // Ví dụ: B-25-015
                // Cắt lấy phần số đuôi (3 ký tự cuối)
                string phanSo = maCu.Substring(maCu.Length - 3);
                int soMoi = int.Parse(phanSo) + 1;

                // Ghép lại: B-25- + 016
                return prefix + soMoi.ToString("D3");
            }
            else
            {
                // Chưa có cuốn nào trong năm nay -> Bắt đầu 001
                return prefix + "001";
            }
        }


        private void FrmThemDS_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Load dữ liệu cho các ComboBox
                LoadCombos();

                // 2. Tạo mã tự động
                txtmas.Text = SinhMaTuDong();
                txtmas.ReadOnly = true; // Không cho sửa mã

                // 3. Set giá trị mặc định
                txtsl.Text = "0";
                txtsl.ReadOnly = true; // Số lượng tồn ban đầu phải là 0 (vì chưa nhập chi tiết)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message);
            }
        }

        private void txtChiNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void btnthem_Click(object sender, EventArgs e)
        {

            if (!txtkt.MaskCompleted)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ kích thước (ví dụ: 14x20)!");
                txtkt.Focus();
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                // Chuẩn bị tham số
                Dictionary<string, object> p = new Dictionary<string, object>();
                p.Add("@MaDS", txtmas.Text);
                p.Add("@MaTG", cbbtg.SelectedValue);
                p.Add("@MaNXB", cbbnxb.SelectedValue);
                p.Add("@MaNN", cbbnn.SelectedValue);
                p.Add("@MaCN", cbbcn.SelectedValue);
                p.Add("@TenDS", txttens.Text.Trim());
                p.Add("@SoTrang", int.Parse(txtst.Text));
                p.Add("@SluongBS", 0); // Mặc định ban đầu là 0
                p.Add("@TomTat", "Sách mới nhập"); // Có thể thêm txtTomTat nếu muốn
                p.Add("@KichThuoc", txtkt.Text.Trim());
                p.Add("@ISBN", txtisbn.Text.Trim());
                
                // Gọi SP thêm mới
                kn.ExecuteSPNonQuery("sp_ThemDauSach", p);

                MessageBox.Show("Thêm đầu sách mới thành công!");

                // Gán mã sách mới vào biến public để Form Kho lấy được
                this.MaSachMoi = txtmas.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
        }

        private void txtkt_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
