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
using DoAn.NhanVien;
using DoAn.QuanLy;
using DoAn;
namespace DoAn
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }
        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string user = txtTaikhoan.Text.Trim();
            string pass = txtMatkhau.Text.Trim();

            string role = TaiKhoanBLL.Login(user, pass);

            if (role == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                return;
            }
            Session.User = user;
            MessageBox.Show("Đăng nhập thành công!");

            // Phân quyền
            if (role == "Admin")
            {
                FormQuanLy f = new FormQuanLy();
                f.Show();
            }
            else
            {
                FormNhanVien f = new FormNhanVien();
                f.Show();
            }

            this.Hide();
        }

        private void KhongChoSpace_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;
        }
    }
}