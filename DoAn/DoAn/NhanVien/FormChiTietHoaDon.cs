using System;
using System.Windows.Forms;
using BLL; // Để gọi được lớp xử lý chi tiết hóa đơn

namespace DoAn.NhanVien
{
    public partial class FormChiTietHoaDon : Form
    {
        private int _maHD;

        // Đây là Constructor: Nó sẽ nhận mã hóa đơn từ Form danh sách gửi sang
        public FormChiTietHoaDon(int maHD)
        {
            InitializeComponent();
            this._maHD = maHD;
            // Gán sự kiện load
            this.Load += FormChiTietHoaDon_Load;
        }

        public void FormChiTietHoaDon_Load(object sender, EventArgs e)
        {
            lblTieuDe.Text = "CHI TIẾT HÓA ĐƠN SỐ: " + _maHD;

            SetUpDataGridView();

            LoadData();
        }

        public void LoadData()
        {
            try
            {
                // Gọi tầng BLL để lấy dữ liệu
                // dgvChiTiet là tên cái bảng bạn vừa kéo vào
                dgvChiTiet.DataSource = ChiTietHoaDonBLL.GetListChiTiet(_maHD);

                // Chỉnh giao diện bảng cho đẹp
                dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvChiTiet.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết: " + ex.Message);
            }
        }
        public void SetUpDataGridView()
        {
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.AutoGenerateColumns = false;

            // 1. Cột Tên Món
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên Món Ăn",
                DataPropertyName = "TenMon", // Khớp với SQL: m.TenMon
                Name = "TenMon"
            });

            // 2. Cột Số Lượng
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Số Lượng",
                DataPropertyName = "SoLuong", // Khớp với SQL: ct.SoLuong
                Name = "SoLuong"
            });

            // 3. Cột Giá
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn Giá",
                DataPropertyName = "Gia", // Khớp với SQL: m.Gia hoặc ct.Gia
                Name = "Gia",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            // 4. Cột Thành Tiền
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thành Tiền",
                DataPropertyName = "ThanhTien", // Khớp với cột tính toán trong SQL
                Name = "ThanhTien",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.ReadOnly = true;
        }
    }
}