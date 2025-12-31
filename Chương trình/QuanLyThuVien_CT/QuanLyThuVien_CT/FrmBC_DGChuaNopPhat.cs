using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
namespace QuanLyThuVien_CT
{
    public partial class FrmBC_DGChuaNopPhat : Form
    {
        public FrmBC_DGChuaNopPhat()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();
        KetNoi kn = new KetNoi();
        private void FrmBC_DGChuaNopPhat_Load(object sender, EventArgs e)
        {
            string tv = @"SELECT * FROM VW_DGCHUATHANHTOAN";
            dt = kn.ExcuteQuery1(tv);
            try
            {
                reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyThuVien_CT.rpt_DGChuaNopPhat.rdlc";
                ReportDataSource rptdts = new ReportDataSource();
                rptdts.Name = "dgchuathanhtoan";
                rptdts.Value = dt;
                reportViewer1.LocalReport.DataSources.Add(rptdts);
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }
    }
}
