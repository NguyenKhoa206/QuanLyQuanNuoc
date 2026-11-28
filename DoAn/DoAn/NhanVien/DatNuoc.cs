using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.NhanVien
{
    public partial class DatNuoc : Form
    {
        //DataTable dùng để lưu trữ tạm thời (các món đã lựa)
        DataTable gioHang = new DataTable();
        public DatNuoc()
        {
            InitializeComponent();
        }

        private void Pic_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            DataRow r = ctrl.Tag as DataRow;

            int maMon = Convert.ToInt32(r["MaMon"]);
            string tenMon = r["TenMon"].ToString();
            decimal gia = Convert.ToDecimal(r["Gia"]);

            // kiểm tra đã có chưa
            var row = gioHang.AsEnumerable().FirstOrDefault(x => x.Field<int>("MaMon") == maMon);

            if (row != null)
            {
                int sl = row.Field<int>("SoLuong") + 1;
                row["SoLuong"] = sl;
                row["ThanhTien"] = sl * gia;
            }
            else
            {
                DataRow newRow = gioHang.NewRow();
                newRow["MaMon"] = maMon;
                newRow["TenMon"] = tenMon;
                newRow["Gia"] = gia;
                newRow["SoLuong"] = 1;
                newRow["ThanhTien"] = gia;

                gioHang.Rows.Add(newRow);
            }
            TinhTongTien();
        }
        private void TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataRow r in gioHang.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
            }

            lbl_tong.Text = "Tổng: " + tong.ToString("N0") + " đ";
        }
        private void LoadDanhMuc()
        {
            tabControl1.TabPages.Clear();

            DataTable dt = DanhMucBLL.GetAll();

            foreach (DataRow r in dt.Rows)
            {
                TabPage tab = new TabPage();
                tab.Text = r["TenDanhMuc"].ToString();
                tab.Tag = r["MaDanhMuc"];

                // tạo FlowLayoutPanel riêng cho tab
                FlowLayoutPanel flp = new FlowLayoutPanel();
                flp.Dock = DockStyle.Fill;
                flp.AutoScroll = true;

                tab.Controls.Add(flp);

                tabControl1.TabPages.Add(tab);
            }
        }
        private void LoadMonTheoDanhMuc(int maDM)
        {
            TabPage tab = tabControl1.SelectedTab;
            if (tab == null) return;

            FlowLayoutPanel flp = tab.Controls[0] as FlowLayoutPanel;
            flp.Controls.Clear();

            DataTable dt = QuanLyMenuBLL.GetByDanhMuc(maDM);

            foreach (DataRow r in dt.Rows)
            {
                bool dangBan = r["TrangThai"] != DBNull.Value && Convert.ToBoolean(r["TrangThai"]);
                if (!dangBan) continue; // Nếu không bán thì bỏ qua, không vẽ Card món này lên màn hình

                Panel card = new Panel();
                card.Width = 150;
                card.Height = 200;
                card.BorderStyle = BorderStyle.FixedSingle;
                card.Margin = new Padding(10);
                card.Padding = new Padding(5);

                // ===== ẢNH =====
                PictureBox pic = new PictureBox();
                pic.Width = 120;
                pic.Height = 100;
                pic.Top = 10;
                pic.Left = (card.ClientSize.Width - pic.Width) / 2;
                pic.SizeMode = PictureBoxSizeMode.StretchImage;

                string img = r["HinhAnh"].ToString();
                string path = Application.StartupPath + "\\Images\\" + img;

                if (File.Exists(path))
                    pic.Image = Image.FromFile(path);

                pic.Tag = r;
                pic.Click += Pic_Click;
                pic.Cursor = Cursors.Hand;

                // ===== TÊN =====
                Label lblName = new Label();
                lblName.Text = r["TenMon"].ToString();
                lblName.Top = pic.Bottom + 8;
                lblName.Width = card.ClientSize.Width;
                lblName.TextAlign = ContentAlignment.MiddleCenter;
                lblName.MaximumSize = new Size(card.Width - 10, 40);
                lblName.AutoEllipsis = true;

                // ===== GIÁ =====
                Label lblPrice = new Label();
                lblPrice.Text = string.Format("{0:N0} đ", r["Gia"]);
                lblPrice.Top = lblName.Bottom + 5;
                lblPrice.Width = card.ClientSize.Width;
                lblPrice.TextAlign = ContentAlignment.MiddleCenter;
                lblPrice.ForeColor = Color.Red;
                lblPrice.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                // ===== ADD =====
                card.Controls.Add(pic);
                card.Controls.Add(lblName);
                card.Controls.Add(lblPrice);
                card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(240, 240, 240);
                card.MouseLeave += (s, e) => card.BackColor = Color.White;

                // click cả card, chữ và giá
                card.Click += (s, e) => Pic_Click(pic, e);
                lblName.Tag = r;
                lblPrice.Tag = r;

                lblName.Click += Pic_Click;
                lblPrice.Click += Pic_Click;

                flp.Controls.Add(card);

            }
        }
        private void DatNuoc_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();

            gioHang.Columns.Clear();
            gioHang.Columns.Add("MaMon", typeof(int));
            gioHang.Columns.Add("TenMon", typeof(string));
            gioHang.Columns.Add("Gia", typeof(decimal));
            gioHang.Columns.Add("SoLuong", typeof(int));
            gioHang.Columns.Add("ThanhTien", typeof(decimal));

            dgv_gio.AutoGenerateColumns = false;
            dgv_gio.Columns.Clear();

            setupDataGridView();


            dgv_gio.DataSource = gioHang;

            //Tải các tab trong sql
            if (tabControl1.TabPages.Count > 0)
            {
                tabControl1.SelectedIndex = 0;

                int maDM = Convert.ToInt32(tabControl1.TabPages[0].Tag);
                LoadMonTheoDanhMuc(maDM);
            }
        }

        private void setupDataGridView()
        {
            // Tên món
            dgv_gio.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenMon",
                HeaderText = "Tên món",
                Name = "TenMon",
                Width = 150
            });

            // Giá
            dgv_gio.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Gia",
                HeaderText = "Giá",
                Name = "Gia",
                DefaultCellStyle = { Format = "N0" }
            });

            // Nút -
            DataGridViewButtonColumn btnMinus = new DataGridViewButtonColumn();
            btnMinus.Name = "Minus";
            btnMinus.HeaderText = "";
            btnMinus.Text = "-";
            btnMinus.Width = 30;
            btnMinus.UseColumnTextForButtonValue = true;
            dgv_gio.Columns.Add(btnMinus);

            // Số lượng
            dgv_gio.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                Name = "SoLuong",
                Width = 50,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // Nút +
            DataGridViewButtonColumn btnPlus = new DataGridViewButtonColumn();
            btnPlus.Name = "Plus";
            btnPlus.HeaderText = "";
            btnPlus.Text = "+";
            btnPlus.Width = 30;
            btnPlus.UseColumnTextForButtonValue = true;
            dgv_gio.Columns.Add(btnPlus);

            // Thành tiền
            dgv_gio.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Name = "ThanhTien",
                DefaultCellStyle = { Format = "N0" }
            });

            // Nút Xóa
            DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
            btnXoa.Name = "Xoa";
            btnXoa.HeaderText = "Xóa";
            btnXoa.Text = "X";
            btnXoa.Width = 40;
            btnXoa.UseColumnTextForButtonValue = true;
            dgv_gio.Columns.Add(btnXoa);

            // Định dạng bảng
            dgv_gio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_gio.AllowUserToAddRows = false;
            dgv_gio.ReadOnly = true;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == null || tabControl1.SelectedTab.Tag == null)
                return;

            int maDM = Convert.ToInt32(tabControl1.SelectedTab.Tag);

            LoadMonTheoDanhMuc(maDM);
        }

        private void dgv_gio_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = gioHang.Rows[e.RowIndex];
            int sl = Convert.ToInt32(row["SoLuong"]);
            decimal gia = Convert.ToDecimal(row["Gia"]);

            string colName = dgv_gio.Columns[e.ColumnIndex].Name;

            // ===== NÚT + =====
            if (colName == "Plus")
            {
                sl++;
                row["SoLuong"] = sl;
                row["ThanhTien"] = sl * gia;
            }

            // ===== NÚT - =====
            else if (colName == "Minus")
            {
                if (sl > 1)
                {
                    sl--;
                    row["SoLuong"] = sl;
                    row["ThanhTien"] = sl * gia;
                }
                else
                {
                    gioHang.Rows.RemoveAt(e.RowIndex);
                }
            }

            // ===== NÚT XÓA =====
            else if (colName == "Xoa")
            {
                gioHang.Rows.RemoveAt(e.RowIndex);
            }

            TinhTongTien();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (gioHang.Rows.Count == 0) return;

            if (MessageBox.Show("Xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                gioHang.Clear();
                TinhTongTien();
            }
        }

        private void btn_thanhToan_Click(object sender, EventArgs e)
        {
            if (gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món!");
                return;
            }

            try
            {
                int maNV = 1;
                string loaiDon = "Tại quầy";

                decimal tong = 0;

                foreach (DataRow r in gioHang.Rows)
                {
                    tong += Convert.ToDecimal(r["ThanhTien"]);
                }

                // ===== TẠO BILL =====
                StringBuilder bill = new StringBuilder();
                bill.AppendLine("===== HÓA ĐƠN =====");
                bill.AppendLine("Ngày: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                bill.AppendLine("---------------------");

                foreach (DataRow r in gioHang.Rows)
                {
                    string ten = r["TenMon"].ToString();
                    int sl = Convert.ToInt32(r["SoLuong"]);
                    decimal tt = Convert.ToDecimal(r["ThanhTien"]);

                    bill.AppendLine($"{ten} x{sl} = {tt:N0} đ");
                }

                bill.AppendLine("---------------------");
                bill.AppendLine("TỔNG: " + tong.ToString("N0") + " đ");
                bill.AppendLine("=====================");

                // ===== XÁC NHẬN =====
                DialogResult confirm = MessageBox.Show(
                    bill.ToString(),
                    "Xác nhận thanh toán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (confirm == DialogResult.No)
                    return;

                // ===== LƯU DB =====
                int maHD = HoaDonBLL.InsertHoaDon(maNV, loaiDon);

                foreach (DataRow r in gioHang.Rows)
                {
                    HoaDonBLL.InsertCTHD(
                        maHD,
                        Convert.ToInt32(r["MaMon"]),
                        Convert.ToInt32(r["SoLuong"]),
                        Convert.ToDecimal(r["Gia"])
                    );
                }

                HoaDonBLL.UpdateTongTien(maHD, tong);

                MessageBox.Show("Thanh toán thành công!");

                gioHang.Clear();
                TinhTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}