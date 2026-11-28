using BLL;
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

namespace DoAn.QuanLy
{
    public partial class XemDoanhThu : Form
    {
        public XemDoanhThu()
        {
            InitializeComponent();
        }
        private void XemDoanhThu_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            dtp_from.Value = new DateTime(today.Year, today.Month, 1);
            dtp_to.Value = today;

            LoadAll();
        }
        private void btn_thongKe_Click(object sender, EventArgs e)
        {
            LoadByDate();
        }
        private void btn_reset_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            dtp_from.Value = new DateTime(today.Year, today.Month, 1); // ngày đầu tháng
            dtp_to.Value = today;

            DataTable dt = DoanhThuBLL.GetAll();
            LoadReport(dt);
        }
        private void LoadAll()
        {
            DataTable dt = DoanhThuBLL.GetAll();
            LoadReport(dt);
        }
        public void LoadReport(DataTable dt)
        {
            ReportDataSource rds = new ReportDataSource("DataSet1", dt);
            reportViewer1.LocalReport.ReportPath = @"QuanLy\BaoCaoDoanhThu.rdlc";
            // reportViewer1.LocalReport.ReportEmbeddedResource = "DoAn.QuanLy.BaoCaoDoanhThu.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }
        private void LoadByDate()
        {
            if (dtp_to.Value < dtp_from.Value)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu");
                return;
            }

            DateTime from = dtp_from.Value.Date;
            DateTime to = dtp_to.Value.Date.AddDays(1).AddSeconds(-1);

            DataTable dt = DoanhThuBLL.GetByDate(from, to);

            LoadReport(dt);
        }
    }
}
