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
    public partial class FrmBC_SachDangMuon : Form
    {
        public FrmBC_SachDangMuon()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable(); 
        KetNoi kn = new KetNoi();
        private void FrmBC_SachDangMuon_Load(object sender, EventArgs e)
        {
            string tv = @"SELECT * FROM VW_SACHDANGMUON";
            dt = kn.ExcuteQuery1(tv);
            try
            {
                reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyThuVien_CT.rpt_sachdangmuon.rdlc";
                ReportDataSource rptdts = new ReportDataSource();
                rptdts.Name = "dts_sachdangmuon";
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
