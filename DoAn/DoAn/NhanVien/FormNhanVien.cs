using DoAn.NhanVien;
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
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
        }
        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_Body.Controls.Clear();
            panel_Body.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                FormDangNhap dangnhap = new FormDangNhap();
                dangnhap.ShowDialog();
                this.Close();
            }
        }

        private void btn_DanhSachHoaDon_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new DanhSachHoaDon());
        }

        private void btn_HoSoTaiKhoan_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new HoSoTaiKhoan());
        }

        private void btn_DatNuoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DatNuoc());
        }
    }
}
