using System.IO;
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

namespace DoAn.QuanLy
{
    public partial class QuanLyMenu : Form
    {
        int maMon = -1;
        string duongDanAnh = "";
        int maDMSelected = -1;
        string tenMonCu = "";
        public QuanLyMenu()
        {
            InitializeComponent();
        }
        private void LoadMenu()
        {
            dgv_menu.DataSource = QuanLyMenuBLL.GetAll();
        }
        private void LoadDanhMuc()
        {
            // Đổ dữ liệu vào bảng danh mục ở Tab 2
            DataTable dt = DanhMucBLL.GetAll();
            dgv_list.DataSource = dt;

            // Cập nhật lại ComboBox ở Tab 1 để dữ liệu luôn mới nhất
            cb_danhMuc.DataSource = dt;
            cb_danhMuc.DisplayMember = "TenDanhMuc";
            cb_danhMuc.ValueMember = "MaDanhMuc";
        }
        private void LoadData()
        {
            LoadMenu();
            LoadDanhMuc();
        }
        private void QuanLyMenu_Load(object sender, EventArgs e)
        {
            SetUpDataGridView();
            SetUpDataGridViewDanhMuc();
            StyleButtons();
            LoadData();

            dgv_menu.Columns["TrangThai"].DefaultCellStyle.BackColor = Color.LightGray;
            cb_trangThai.Items.Clear();
            cb_trangThai.Items.Add("Đang bán");
            cb_trangThai.Items.Add("Ngừng bán");
        }

        private void btn_hinhAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // tạo thư mục Images nếu chưa có
                string folder = Application.StartupPath + "\\Images\\";
                Directory.CreateDirectory(folder);

                // lấy tên file
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ofd.FileName);

                // đường dẫn mới
                string newPath = folder + fileName;

                // copy ảnh vào project
                File.Copy(ofd.FileName, newPath, true);

                // lưu đường dẫn
                duongDanAnh = fileName;

                string path = folder + duongDanAnh;

                if (File.Exists(path))
                {
                    pictureBox.ImageLocation = path;
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    pictureBox.Image = null;
                }
            }
        }

        private void dgv_menu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgv_menu.Rows[e.RowIndex];
                maMon = Convert.ToInt32(row.Cells["MaMon"].Value);
                txt_mon.Text = row.Cells["TenMon"].Value.ToString();
                tenMonCu = row.Cells["TenMon"].Value.ToString();
                txt_gia.Text = row.Cells["Gia"].Value?.ToString() ?? "";
                if (row.Cells["MaDanhMuc"].Value != DBNull.Value)
                    cb_danhMuc.SelectedValue = row.Cells["MaDanhMuc"].Value;
                duongDanAnh = row.Cells["HinhAnh"].Value?.ToString();

                string folder = Application.StartupPath + "\\Images\\";
                string path = folder + duongDanAnh;

                if (!string.IsNullOrEmpty(duongDanAnh) && File.Exists(path))
                {
                    pictureBox.ImageLocation = path;
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    pictureBox.Image = null;
                }
                bool trangThai = false;

                var cellValue = row.Cells["TrangThai"].Value;

                if (cellValue != null && cellValue != DBNull.Value)
                {
                    trangThai = Convert.ToBoolean(cellValue);
                }

                cb_trangThai.SelectedIndex = trangThai ? 0 : 1;
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            decimal gia;
            if (string.IsNullOrWhiteSpace(txt_mon.Text))
            {
                MessageBox.Show("Nhập tên món");
                return;
            }
            if (QuanLyMenuBLL.KiemTraTrungTenMon(txt_mon.Text))
            {
                MessageBox.Show("Tên món đã tồn tại");
                txt_mon.Focus();
                return;
            }
            if (!decimal.TryParse(txt_gia.Text, out gia))
            {
                MessageBox.Show("Giá không hợp lệ");
                return;
            }

            if (cb_danhMuc.SelectedValue == null)
            {
                MessageBox.Show("Chọn danh mục");
                return;
            }

            bool trangThai = cb_trangThai.SelectedIndex == 0;

            bool kq = QuanLyMenuBLL.Insert(
                txt_mon.Text,
                gia,
                Convert.ToInt32(cb_danhMuc.SelectedValue),
                duongDanAnh,
                trangThai
            );

            if (kq)
            {
                MessageBox.Show("Thêm thành công");
                LoadMenu();
                ClearForm();
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (maMon == -1)
            {
                MessageBox.Show("Chọn món");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_mon.Text))
            {
                MessageBox.Show("Nhập tên món");
                return;
            }
            string tenMoi=txt_mon.Text.Trim();
            if (tenMoi.ToLower() != tenMonCu.ToLower())
            {
                if (QuanLyMenuBLL.KiemTraTrungTenMon(txt_mon.Text))
                {
                    MessageBox.Show("Tên món đã tồn tại");
                    txt_mon.Focus();
                    return;
                }
            }
            decimal gia;
            if (!decimal.TryParse(txt_gia.Text, out gia))
            {
                MessageBox.Show("Giá không hợp lệ");
                return;
            }

            if (cb_danhMuc.SelectedValue == null)
            {
                MessageBox.Show("Chọn danh mục");
                return;
            }
            bool trangThai = cb_trangThai.SelectedIndex == 0;

            bool kq = QuanLyMenuBLL.Update(
                maMon,
                txt_mon.Text,
                gia,
                Convert.ToInt32(cb_danhMuc.SelectedValue),
                duongDanAnh,
                trangThai
            );

            if (MessageBox.Show("Cập nhật món?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            if (kq)
            {
                MessageBox.Show("Sửa thành công");
                LoadMenu();
                ClearForm();
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (maMon == -1)
            {
                MessageBox.Show("Chọn món");
                return;
            }

            if (MessageBox.Show("Xóa món?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool kq = QuanLyMenuBLL.Delete(maMon);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công");
                    LoadMenu();
                    ClearForm();
                }
            }
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            maMon = -1;

            txt_mon.Clear();
            txt_gia.Clear();
            duongDanAnh = "";

            cb_danhMuc.SelectedIndex = -1;
            cb_trangThai.SelectedIndex = 0;

            pictureBox.Image = null;
            pictureBox.ImageLocation = null;
        }

        private void dgv_menu_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgv_menu.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.Cancel = true;
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            dgv_menu.DataSource = QuanLyMenuBLL.Search(txt_search.Text);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab.Name == "tabPage1") // Giả sử Tab 1 tên là tpMenu
            {
                LoadDanhMuc(); // Refresh combobox
                LoadMenu();
            }
            else // Sang Tab Danh mục
            {
                LoadDanhMuc(); // Refresh bảng danh mục
            }
        }

        private void btn_addList_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBox_list.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }
            if (DanhMucBLL.KiemTraTrungTenDM(txtBox_list.Text))
            {
                MessageBox.Show("Tên danh mục đã tồn tại");
                txtBox_list.Focus();
                txtBox_list.SelectAll();
                return;
            }
            if (DanhMucBLL.Insert(txtBox_list.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadDanhMuc(); // Hàm này load lại dgv_danhMuc và cb_danhMuc
                txtBox_list.Clear();
            }
        }

        private void btn_updateList_Click(object sender, EventArgs e)
        {
            if (maDMSelected == -1)
            {
                MessageBox.Show("Hãy chọn danh mục cần sửa từ bảng!");
                return;
            }
            if (DanhMucBLL.KiemTraTrungTenDM(txtBox_list.Text))
            {
                MessageBox.Show("Tên danh mục đã tồn tại");
                txtBox_list.Focus();
                txtBox_list.SelectAll();
                return;
            }
            if (DanhMucBLL.Update(maDMSelected, txtBox_list.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadDanhMuc();
            }
        }

        private void btn_deleteList_Click(object sender, EventArgs e)
        {
            try
            {
                if (maDMSelected == -1)
                {
                    MessageBox.Show("Vui lòng chọn một danh mục để xóa.");
                    return;
                }

                // Bước 1: Hỏi xác nhận (Rất quan trọng để tránh bấm nhầm)
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No) return;

                // Bước 2: Gọi BLL xử lý
                int ketQua = DanhMucBLL.XoaDanhMuc(maDMSelected);

                if (ketQua > 0)
                {
                    MessageBox.Show($"Không thể xóa! Danh mục này hiện đang chứa {ketQua} món ăn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ketQua == 0)
                {
                    MessageBox.Show("Xóa danh mục thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhMuc(); // Load lại GridView
                    txtBox_list.Clear();
                    maDMSelected = -1;
                }
                else
                {
                    MessageBox.Show("Danh mục này không còn tồn tại trong hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhMuc();
                }
            }
            catch (Exception ex)
            {
                // Hiện lỗi chi tiết nếu bạn vẫn đang trong quá trình phát triển (Debug)
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_resetList_Click(object sender, EventArgs e)
        {
            maDMSelected = -1;
            txtBox_list.Clear();
        }

        private void dgv_list_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgv_list.Rows[e.RowIndex];
                maDMSelected = Convert.ToInt32(row.Cells["MaDanhMuc"].Value);
                txtBox_list.Text = row.Cells["TenDanhMuc"].Value.ToString();
            }
        }
        private void SetUpDataGridView()
        {
            // 1. Màu nền và viền tổng thể
            dgv_menu.BackgroundColor = Color.White;
            dgv_menu.BorderStyle = BorderStyle.None;
            dgv_menu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_menu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_menu.MultiSelect = false;

            // 2. Thiết lập Header (Tiêu đề)
            dgv_menu.EnableHeadersVisualStyles = false; // Bắt buộc để đổi màu Header
            dgv_menu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Màu nền tiêu đề: Xanh đậm giống mẫu Nhân viên
            dgv_menu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgv_menu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_menu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv_menu.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv_menu.ColumnHeadersHeight = 40;

            // 3. Thiết lập dòng dữ liệu (Rows)
            dgv_menu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 250); // Màu xanh nhạt khi chọn
            dgv_menu.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 120, 215);
            dgv_menu.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv_menu.RowTemplate.Height = 35;

            // 4. Ẩn các thành phần thừa
            dgv_menu.RowHeadersVisible = false; // Ẩn cột trống bên trái
            dgv_menu.AllowUserToAddRows = false;

            // 5. Tự động giãn cột
            dgv_menu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cấu hình tương tự cho dgv_list (Danh mục) nếu bạn muốn đồng bộ
            dgv_list.BackgroundColor = Color.White;
            dgv_list.RowHeadersVisible = false;
            dgv_list.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgv_list.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_list.EnableHeadersVisualStyles = false;

            dgv_menu.Columns.Clear();
            dgv_menu.AutoGenerateColumns = false; // Chặn tự tạo cột để kiểm soát thứ tự
            // 1. Mã món
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaMon",
                HeaderText = "Mã món",
                Name = "MaMon",
            });

            // 2. Tên món
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenMon",
                HeaderText = "Tên món",
                Name = "TenMon",
            });

            // 3. Giá (Định dạng phân cách hàng nghìn)
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Gia",
                HeaderText = "Giá",
                Name = "Gia",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 4. Mã danh mục (Thường sẽ ẩn đi vì người dùng chỉ cần xem Tên danh mục)
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaDanhMuc",
                HeaderText = "Mã DM",
                Name = "MaDanhMuc",
                Visible = false // Ẩn cột này
            });

            // 5. Tên danh mục
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenDanhMuc",
                HeaderText = "Danh mục",
                Name = "TenDanhMuc",
            });

            // 6. Hình ảnh (Lưu tên file ảnh)
            dgv_menu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HinhAnh",
                HeaderText = "Hình ảnh",
                Name = "HinhAnh",
            });

            // 7. Trạng thái (Sử dụng CheckBoxColumn vì dữ liệu đang ở dạng boolean/bit)
            dgv_menu.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Đang bán",
                Name = "TrangThai",
            });
            dgv_menu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_menu.AllowUserToAddRows = false;
            dgv_menu.ReadOnly = true;
        }
        private void SetUpDataGridViewDanhMuc()
        {
            // Cấu hình bảng giống hệt dgv_menu và ảnh image_5759dc.png
            dgv_list.BackgroundColor = Color.White;
            dgv_list.BorderStyle = BorderStyle.None;
            dgv_list.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_list.RowHeadersVisible = false;
            dgv_list.AllowUserToAddRows = false;
            dgv_list.ReadOnly = true;

            // Header màu xanh dương
            dgv_list.EnableHeadersVisualStyles = false;
            dgv_list.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv_list.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgv_list.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_list.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv_list.ColumnHeadersHeight = 40;

            // Dòng dữ liệu
            dgv_list.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 250);
            dgv_list.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 120, 215);
            dgv_list.RowTemplate.Height = 35;

            dgv_list.AutoGenerateColumns = false;
            dgv_list.Columns.Clear();

            dgv_list.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaDanhMuc",
                HeaderText = "Mã danh mục",
                Name = "MaDanhMuc",
                Width = 120
            });

            dgv_list.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenDanhMuc",
                HeaderText = "Tên danh mục",
                Name = "TenDanhMuc",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void StyleButtons()
        {
            // Áp dụng style cho các nút ở Tab Danh mục để giống image_5759dc.png
            var buttons = new List<Button> { btn_addList, btn_updateList, btn_deleteList, btn_resetList };
            foreach (var btn in buttons)
            {
                btn.BackColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.Silver;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;
                btn.Height = 35; // Chiều cao nút vừa phải
            }
        }

        private void txt_searchList_TextChanged(object sender, EventArgs e)
        {
            if (dgv_list.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format("TenDanhMuc LIKE '%{0}%'", txt_searchList.Text);
            }
        }

        private void txt_gia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_mon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
