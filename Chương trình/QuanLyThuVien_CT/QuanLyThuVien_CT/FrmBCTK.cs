using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Thư viện SQL
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // Thư viện Báo cáo

namespace QuanLyThuVien_CT
{
    // ĐỔI TÊN CLASS THÀNH FrmBCTK (Không dùng dtpDenNgay nữa)
    public partial class FrmBCTK : Form
    {
        KetNoi kn = new KetNoi();

        public FrmBCTK()
        {
            InitializeComponent();
        }

        private void FrmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            // 1. Cài đặt mặc định ngày tháng (Từ đầu tháng đến hiện tại)
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // 2. Nạp danh sách loại báo cáo
            cbbLoaiBaoCao.Items.Clear();
            cbbLoaiBaoCao.Items.Add("Báo cáo Tiền Phạt");
            cbbLoaiBaoCao.Items.Add("Báo cáo Sách Mượn");
            cbbLoaiBaoCao.Items.Add("Báo cáo Nhập Kho"); 
            cbbLoaiBaoCao.SelectedIndex = 0;

            this.reportViewer1.RefreshReport();
        }

        // --- SỰ KIỆN CÁC NÚT CHỌN NHANH THỜI GIAN ---
        private void btnThangNay_Click(object sender, EventArgs e)
        {
            // Từ ngày 1 tháng này -> Hôm nay
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
        }

        private void btnQuy1_Click(object sender, EventArgs e) // Nút Quý Này
        {
            // Quý hiện tại
            int quy = (DateTime.Now.Month - 1) / 3 + 1;
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, (quy - 1) * 3 + 1, 1);
            // Ngày cuối quý: Lấy ngày đầu quý sau trừ 1 ngày
            dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(3).AddDays(-1);
        }

        private void btnNamNay_Click(object sender, EventArgs e) // Nút Năm Nay (bạn cần gán sự kiện này cho nút btnNamNay)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = new DateTime(DateTime.Now.Year, 12, 31);
        }

        // --- SỰ KIỆN XEM BÁO CÁO ---
        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            string loaiBC = cbbLoaiBaoCao.Text;
            DateTime tuNgay = dtpTuNgay.Value;
            DateTime denNgay = dtpDenNgay.Value;

            // Xóa dữ liệu cũ trên Viewer
            reportViewer1.LocalReport.DataSources.Clear();

            try
            {
                if (loaiBC == "Báo cáo Tiền Phạt")
                {
                    reportViewer1.LocalReport.DataSources.Clear();

  
                            SqlParameter[] p = {
                    new SqlParameter("@TuNgay", dtpTuNgay.Value.Date), 
                    new SqlParameter("@DenNgay", dtpDenNgay.Value.Date)
                };


                    DataTable dt = kn.ExecuteSPQuery("sp_BaoCao_TienPhat", p);

                    // Kiểm tra xem DataTable có dòng nào không (Debug)
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu nào trong khoảng thời gian này!");
                    }


                    ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                    reportViewer1.LocalReport.DataSources.Add(rds);
                    reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyThuVien_CT.rptTienPhat.rdlc";
                    reportViewer1.RefreshReport();
                }
                else if (loaiBC == "Báo cáo Sách Mượn")
                {
                    SqlParameter[] p = { new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay) };
                    DataTable dt = kn.ExecuteSPQuery("sp_BaoCao_MuonSach", p);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"Không tìm thấy dữ liệu từ ngày {tuNgay:dd/MM} đến {denNgay:dd/MM}.\nHãy thử chọn khoảng thời gian rộng hơn (ví dụ: Năm nay).", "Thông báo");
                        return;
                    }

                    reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyThuVien_CT.rptMuonSach.rdlc";
                    // Tên "DataSetMuonSach" ở dòng dưới PHẢI KHỚP 100% với tên trong file .rdlc (XML)
                    reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetMuonSach", dt));
                }
                else if (loaiBC == "Báo cáo Nhập Kho") 
                {
                    SqlParameter[] p = { new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay) };
                    DataTable dt = kn.ExecuteSPQuery("sp_BaoCao_NhapKho", p);

                    reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyThuVien_CT.rptNhapKho.rdlc";
                    // Lưu ý: Tên DataSet trong ngoặc "DataSetNhapKho" phải trùng với tên trong file XML rptNhapKho.rdlc
                    reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetNhapKho", dt));
                }

                reportViewer1.RefreshReport();

                // 3. Refresh để hiển thị
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo báo cáo: " + ex.Message);
            }
        }
    }
}