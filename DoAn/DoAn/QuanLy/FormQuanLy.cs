using DoAn.QuanLy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class FormQuanLy : Form
    {
        public FormQuanLy()
        {
            InitializeComponent();
        }
        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Hide();
                currentFormChild.Dispose();
            }

            currentFormChild = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel_Body.Controls.Clear();
            panel_Body.Controls.Add(childForm);
            panel_Body.Tag = childForm;

            childForm.Show();
            childForm.BringToFront();
        }

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn đăng xuất không?","Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                FormDangNhap dangnhap = new FormDangNhap();
                dangnhap.ShowDialog();
                this.Close();
            }
        }
        private void btn_QuanLyMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyMenu());
        }
        private void btn_QuanLyNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyNhanVien());
        }

        private void btn_ThongTinTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ThongTinTaiKhoan());
        }

        private void btn_LichSuThanhToan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new LichSuThanhToan());
        }

        private void btn_XemDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new XemDoanhThu());
        }

        private void FormQuanLy_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_QuanLyMenu_Click_1(object sender, EventArgs e)
        {

        }
    }
}