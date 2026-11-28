using BLL;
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

namespace DoAn.QuanLy
{
    public partial class LichSuThanhToan : Form
    {
        public LichSuThanhToan()
        {
            InitializeComponent();
        }

        private void LichSuThanhToan_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            dtp_from.Value = new DateTime(today.Year, today.Month, 1); // ngày đầu tháng
            dtp_to.Value = today;

            LoadByDate();
        }
        public void LoadAll()
        {
            DataTable dt = LichSuThanhToanBLL.GetAll();
            LoadReport(dt);
        }
        public void LoadReport(DataTable dt)
        {

            ReportDataSource rds = new ReportDataSource("DataSet1", dt);

            reportViewer1.LocalReport.ReportPath = @"QuanLy\BaoCaoLichSu.rdlc";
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

            DataTable dt = LichSuThanhToanBLL.GetReport(from, to);

            LoadReport(dt);
        }
        private void btn_accept_Click(object sender, EventArgs e)
        {
            LoadByDate();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            dtp_from.Value = new DateTime(today.Year, today.Month, 1); // ngày đầu tháng
            dtp_to.Value = today;

            LoadByDate();
        }

        private void dtp_to_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
