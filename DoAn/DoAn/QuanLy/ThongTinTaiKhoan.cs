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
using DoAn;

namespace DoAn
{
    public partial class ThongTinTaiKhoan : Form
    {
        public ThongTinTaiKhoan()
        {
            InitializeComponent();
        }
        private void ThongTinTaiKhoan_Load(object sender, EventArgs e)
        {
            DataTable dt = TaiKhoanBLL.GetThongTin(Session.User);
            if (dt.Rows.Count > 0)
            {
                txtbox_taiKhoan.Text = dt.Rows[0]["TenDangNhap"].ToString();
                txtbox_hoTen.Text = dt.Rows[0]["TenNV"].ToString();
                txtbox_sdt.Text = dt.Rows[0]["DienThoai"].ToString();
                txtbox_email.Text = dt.Rows[0]["Email"].ToString();
                txtbox_chucVu.Text = dt.Rows[0]["ChucVu"].ToString();
            }
            txtbox_taiKhoan.Enabled = false;
            txtbox_hoTen.Enabled = false;
            txtbox_sdt.Enabled = false;
            txtbox_email.Enabled = false;
            txtbox_chucVu.Enabled = false;

            txtbox_oldPass.PasswordChar = '*';
            txtbox_newPass1.PasswordChar = '*';
            txtbox_newPass2.PasswordChar = '*';
        }
        private void btn_update_Click(object sender, EventArgs e)
        {
            string user = Session.User;
            string oldPass = txtbox_oldPass.Text;
            string newPass = txtbox_newPass1.Text;
            string confirm = txtbox_newPass2.Text;

            string result = TaiKhoanBLL.DoiMatKhau(user, oldPass, newPass, confirm);

            MessageBox.Show(result);
            txtbox_oldPass.Text = "";
            txtbox_newPass1.Text = "";
            txtbox_newPass2.Text = "";
        }

        private void checkBox_hide_CheckedChanged(object sender, EventArgs e)
        {
            bool show = checkBox_hide.Checked;

            // tắt cái dấu chấm tròn hệ thống đi thì cái '\0' mới có tác dụng
            txtbox_oldPass.UseSystemPasswordChar = !show;
            txtbox_newPass1.UseSystemPasswordChar = !show;
            txtbox_newPass2.UseSystemPasswordChar = !show;

            char c = show ? '\0' : '*';
            txtbox_oldPass.PasswordChar = c;
            txtbox_newPass1.PasswordChar = c;
            txtbox_newPass2.PasswordChar = c;
        }

        private void KhongChoSpace_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;
        }
    }
}
