using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyThuVien_CT
{
    public partial class FrmDashboard : Form
    {
        KetNoi kn = new KetNoi();

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            // Mặc định lấy 30 ngày gần nhất
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            LoadData();
        }

      

        private void LoadData()
        {
            LoadThongKeTongQuat(); // Cái này là số liệu tĩnh (thẻ màu), ko cần lọc ngày

            DateTime tuNgay = dtpTuNgay.Value;
            DateTime denNgay = dtpDenNgay.Value;

            LoadChartTrends(tuNgay, denNgay);
            LoadChartTopBooks(tuNgay, denNgay);
            LoadChartReaderRatio(tuNgay, denNgay);
            LoadRecentActivities();
        }

        private void LoadThongKeTongQuat()
        {
            try
            {
                lblTotalBooks.Text = kn.ExecuteScalar1("SELECT COUNT(*) FROM DauSach").ToString();
                lblTotalMembers.Text = kn.ExecuteScalar1("SELECT COUNT(*) FROM DocGia WHERE TrangThaiHoatDong = 1").ToString();
                lblBorrowedBooks.Text = kn.ExecuteScalar1("SELECT COUNT(*) FROM ChiTietMuonTra WHERE NgayTraThucTe IS NULL").ToString();
                lblOverdueBooks.Text = kn.ExecuteScalar1("SELECT COUNT(*) FROM ChiTietMuonTra WHERE NgayTraThucTe IS NULL AND HanTra < GETDATE()").ToString();
            }
            catch { }
        }

        private void LoadChartTrends(DateTime start, DateTime end)
        {
            // Biểu đồ đường/miền: Xu hướng mượn theo ngày
            string sql = $@"
                SELECT FORMAT(NgayMuon, 'dd/MM') AS Ngay, COUNT(*) AS SoLuong 
                FROM PhieuMuon 
                WHERE NgayMuon BETWEEN '{start:yyyy-MM-dd}' AND '{end:yyyy-MM-dd}'
                GROUP BY NgayMuon 
                ORDER BY NgayMuon";

            DataTable dt = kn.ExcuteQuery1(sql);

            chartTrends.Series.Clear();
            Series s = chartTrends.Series.Add("Lượt Mượn");
            s.ChartType = SeriesChartType.SplineArea;
            s.Color = System.Drawing.Color.FromArgb(22, 160, 133); // Xanh Teal

            foreach (DataRow row in dt.Rows)
            {
                int i = s.Points.AddXY(row["Ngay"], row["SoLuong"]);
                // Tooltip: Rà chuột vào hiện thông tin
                s.Points[i].ToolTip = $"Ngày: {row["Ngay"]}\nSố lượng: {row["SoLuong"]}";
                s.Points[i].Label = row["SoLuong"].ToString(); // Hiện số trên đỉnh
            }
        }

        private void LoadChartTopBooks(DateTime start, DateTime end)
        {
            // Biểu đồ cột ngang: Top 5 sách mượn nhiều nhất
            string sql = $@"
                SELECT TOP 5 DS.TenDS, COUNT(*) AS SoLuong
                FROM ChiTietMuonTra CT
                JOIN PhieuMuon PM ON CT.MaPM = PM.MaPM
                JOIN BanSaoSach BS ON CT.MaBS = BS.MaBS
                JOIN DauSach DS ON BS.MaDS = DS.MaDS
                WHERE PM.NgayMuon BETWEEN '{start:yyyy-MM-dd}' AND '{end:yyyy-MM-dd}'
                GROUP BY DS.TenDS
                ORDER BY COUNT(*) DESC";

            DataTable dt = kn.ExcuteQuery1(sql);

            chartTopBooks.Series.Clear();
            Series s = chartTopBooks.Series.Add("Sách");
            s.ChartType = SeriesChartType.Bar; // Cột ngang
            s.Color = System.Drawing.Color.FromArgb(52, 152, 219); // Xanh dương

            foreach (DataRow row in dt.Rows)
            {
                int i = s.Points.AddXY(row["TenDS"], row["SoLuong"]);
                s.Points[i].ToolTip = $"{row["TenDS"]}\nĐã mượn: {row["SoLuong"]} lần";
                s.Points[i].Label = row["SoLuong"].ToString();
            }
        }

        private void LoadChartReaderRatio(DateTime start, DateTime end)
        {
            // Biểu đồ tròn: Tỷ lệ độc giả mượn trong khoảng thời gian này
            string sql = $@"
                SELECT LD.TenLoaiDG, COUNT(DISTINCT PM.MaPM) AS SoLuot
                FROM PhieuMuon PM
                JOIN DocGia DG ON PM.MaDG = DG.MaDG
                JOIN LoaiDG LD ON DG.MaLoaiDG = LD.MaLoaiDG
                WHERE PM.NgayMuon BETWEEN '{start:yyyy-MM-dd}' AND '{end:yyyy-MM-dd}'
                GROUP BY LD.TenLoaiDG";

            DataTable dt = kn.ExcuteQuery1(sql);

            chartReaderRatio.Series.Clear();
            Series s = chartReaderRatio.Series.Add("TyLe");
            s.ChartType = SeriesChartType.Doughnut;

            foreach (DataRow row in dt.Rows)
            {
                int i = s.Points.AddXY(row["TenLoaiDG"], row["SoLuot"]);
                s.Points[i].ToolTip = $"{row["TenLoaiDG"]}: {row["SoLuot"]} lượt mượn";
                s.Points[i].Label = "#PERCENT"; // Hiện phần trăm
                s.Points[i].LegendText = row["TenLoaiDG"].ToString();
            }
        }

        private void LoadRecentActivities()
        {
            string sql = @"
                SELECT TOP 10 
                    PM.MaPM, DG.HoTen, TT.HoTenTT, FORMAT(PM.NgayMuon, 'dd/MM/yyyy') as Ngay
                FROM PhieuMuon PM
                JOIN DocGia DG ON PM.MaDG = DG.MaDG
                JOIN ThuThu TT ON PM.MaTT = TT.MaTT
                ORDER BY PM.NgayMuon DESC";

            DataTable dt = kn.ExcuteQuery1(sql);
            dgvRecentActivities.DataSource = dt;
            dgvRecentActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Đổi tên cột cho đẹp
            if (dgvRecentActivities.Columns.Count > 0)
            {
                dgvRecentActivities.Columns[0].HeaderText = "Mã Phiếu";
                dgvRecentActivities.Columns[1].HeaderText = "Độc Giả";
                dgvRecentActivities.Columns[2].HeaderText = "Thủ Thư";
                dgvRecentActivities.Columns[3].HeaderText = "Ngày Mượn";
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void pnlFilter_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn30ngay_Click(object sender, EventArgs e)
        {
            // 1. Cập nhật lại DateTimePicker về 30 ngày gần nhất
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            // 2. Gọi lại hàm tải dữ liệu (nó sẽ lấy giá trị mới từ DateTimePicker để query)
            LoadData();
        }
    }
}