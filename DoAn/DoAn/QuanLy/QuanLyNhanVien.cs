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
    public partial class QuanLyNhanVien : Form
    {
        int maNV = -1;
        public QuanLyNhanVien()
        {
            InitializeComponent();
        }
        
        private void LoadData()
        {
            dataGridView.DataSource = NhanVienBLL.GetAll();
        }
        private void ClearForm()
        {
            // Mặc Định dọn sạch box
            maNV = -1;

            txtBox_taiKhoan.Clear();
            txtBox_Password.Clear();
            txtBox_hoTen.Clear();
            txtBox_sdt.Clear();
            txtBox_email.Clear();

            cbBox_gioitinh.SelectedIndex = -1;
            cbBox_vaiTro.SelectedIndex = -1;
            cbBox_chucvu.SelectedIndex = -1;
        }
        private void QuanLyNhanVien_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadData();
            cbBox_gioitinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            cbBox_vaiTro.Items.Add("Admin");
            cbBox_vaiTro.Items.Add("Nhân viên");
            txtBox_Password.PasswordChar = '*';

        }
        private void SetupDataGridView()
        {
            dataGridView.Columns.Clear();
            dataGridView.AutoGenerateColumns = false; // Chặn tự tạo cột để kiểm soát thứ tự

            // 1. Cột Mã Nhân viên
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã Nhân Viên", Name="MaNV" });

            // 2. Cột Tên Nhân Viên
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenNV", HeaderText = "Tên Nhân Viên", Name = "TenNV" });

            // 3. Cột Giới Tính
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioiTinh", HeaderText = "Giới Tính", Name = "GioiTinh" });

            // 4. Cột Điện Thoại
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DienThoai", HeaderText = "Điện Thoại", Name = "DienThoai" });

            // 5. Cột Email
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "Email" });

            // 6. Cột Chức Vụ
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ChucVu", HeaderText = "Chức Vụ", Name = "ChucVu" });
            
            // 7. Cột Tên Đăng Nhập
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDangNhap", HeaderText = "Tài khoản", Name = "TenDangNhap" });
            
            // 8. Cột Mật Khẩu
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn{ DataPropertyName = "MatKhau",HeaderText = "Mật khẩu", Name = "MatKhau" });

            // 9. Cột Vai Trò
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn{ DataPropertyName = "VaiTro", HeaderText = "Vai trò", Name = "VaiTro" });

            // Định dạng bảng
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.ReadOnly = true;
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                txtBox_taiKhoan.Text = row.Cells["TenDangNhap"].Value?.ToString();
                txtBox_Password.Text = row.Cells["MatKhau"].Value?.ToString();
                txtBox_hoTen.Text = row.Cells["TenNV"].Value?.ToString();
                txtBox_sdt.Text = row.Cells["DienThoai"].Value?.ToString();
                txtBox_email.Text = row.Cells["Email"].Value?.ToString();
                cbBox_gioitinh.Text = row.Cells["GioiTinh"].Value?.ToString();
                cbBox_chucvu.Text = row.Cells["ChucVu"].Value?.ToString();
                string role = row.Cells["VaiTro"].Value?.ToString();

                cbBox_vaiTro.Text = role == "NhanVien" ? "Nhân viên" : "Admin";

                // gọi lại để load chức vụ
                cbBox_vaiTro.Text = (role == "NhanVien") ? "Nhân viên" : "Admin";
                cbBox_chucvu.Text = row.Cells["ChucVu"].Value?.ToString();
            }
        }
        private void checkBox_hide_CheckedChanged(object sender, EventArgs e)
        {
            bool show = checkBox_hide.Checked;
            txtBox_Password.UseSystemPasswordChar = !show;

            char c = checkBox_hide.Checked ? '\0' : '*';
            txtBox_Password.PasswordChar = c;
        }
        //thêm
        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!KiemTraLogic())
            {
                return;
            }

            string role = cbBox_vaiTro.Text == "Nhân viên" ? "NhanVien" : "Admin";

            bool kq = NhanVienBLL.Insert(
                txtBox_hoTen.Text,
                cbBox_gioitinh.Text,
                txtBox_sdt.Text,
                txtBox_email.Text,
                cbBox_chucvu.Text,
                txtBox_taiKhoan.Text,
                txtBox_Password.Text,
                role
            );

            if (kq)
            {
                MessageBox.Show("Thêm thành công");
                LoadData();
                ClearForm();
            }
        }
        //xoá
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (maNV == -1)
            {
                MessageBox.Show("Chọn nhân viên");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool kq = NhanVienBLL.Delete(maNV);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công");
                    LoadData();
                    ClearForm();
                }
            }
        }
        //reset
        private void btn_reset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        //update
        private void btn_update_Click(object sender, EventArgs e)
        {
            if (maNV == -1)
            {
                MessageBox.Show("Chọn nhân viên trước");
                return;
            }
            if (!KiemTraLogic(isUpdate: true)) return;

            string role = cbBox_vaiTro.Text == "Nhân viên" ? "NhanVien" : "Admin";

            bool kq = NhanVienBLL.Update(
                maNV,
                txtBox_hoTen.Text,
                cbBox_gioitinh.Text,
                txtBox_sdt.Text,
                txtBox_email.Text,
                cbBox_chucvu.Text,
                txtBox_taiKhoan.Text,
                txtBox_Password.Text,
                role
            );

            if (kq)
            {
                MessageBox.Show("Sửa thành công");
                LoadData();
            }
        }

        private void cbBox_vaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbBox_chucvu.Items.Clear();
            string selectedRole = cbBox_vaiTro.SelectedItem?.ToString() ?? cbBox_vaiTro.Text;

            if (selectedRole == "Admin")
            {
                cbBox_chucvu.Items.Add("Quản lý");
                cbBox_chucvu.Items.Add("Công tác viên");
            }
            else if (selectedRole == "Nhân viên")
            {
                cbBox_chucvu.Items.Add("Thu ngân");
                cbBox_chucvu.Items.Add("Phục vụ");
                cbBox_chucvu.Items.Add("Pha chế");
            }

            if (cbBox_chucvu.Items.Count > 0)
            {
                cbBox_chucvu.SelectedIndex = 0;
            }
        }
        private bool KiemTraLogic(bool isUpdate = false)
        {
            // 1. Chuẩn hóa dữ liệu đầu vào (Xóa khoảng trắng thừa)
            string taiKhoan = txtBox_taiKhoan.Text.Trim();
            string matKhau = txtBox_Password.Text; // Mật khẩu không nên trim nếu người dùng cố ý để dấu cách
            string hoTen = txtBox_hoTen.Text.Trim();
            string email = txtBox_email.Text.Trim();
            string sdt = txtBox_sdt.Text.Trim();

            // 2. Kiểm tra trống
            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Tài khoản, Mật khẩu và Họ tên không được để trống!", "Thông báo");
                return false;
            }

            // 3. Kiểm tra độ dài & định dạng
            if (matKhau.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!");
                return false;
            }

            if (sdt.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải nhập đúng 10 con số!");
                return false;
            }

            // Kiểm tra email: có dấu @ và ít nhất một dấu . sau dấu @
            if (!email.Contains("@") || !email.Split('@').Last().Contains("."))
            {
                MessageBox.Show("Email không đúng định dạng (Ví dụ: ten@gmail.com)!");
                return false;
            }

            // 4. Kiểm tra ComboBox
            if (cbBox_vaiTro.SelectedIndex == -1 || cbBox_gioitinh.SelectedIndex == -1 || cbBox_chucvu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Vai trò, Giới tính và Chức vụ!");
                return false;
            }

            // 5. Kiểm tra trùng lặp từ Database (BLL)
            if (isUpdate)
            {
                if (NhanVienBLL.KiemTraEmailKhac(email, maNV))
                {
                    MessageBox.Show("Email này đã được sử dụng bởi một nhân viên khác!");
                    return false;
                }
            }
            else
            {
                if (NhanVienBLL.KiemTraTrungEmail(email))
                {
                    MessageBox.Show("Email này đã tồn tại trong hệ thống!");
                    return false;
                }

                if (TaiKhoanBLL.KiemTraTrungTaiKhoan(taiKhoan))
                {
                    MessageBox.Show("Tên tài khoản này đã tồn tại!");
                    return false;
                }
            }

            return true;
        }

        private void txtBox_sdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (0-9) và phím xóa (BackSpace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Chặn ký tự không phải số
            }
        }

        private void KhongChoSpace_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;
        }
    }
}