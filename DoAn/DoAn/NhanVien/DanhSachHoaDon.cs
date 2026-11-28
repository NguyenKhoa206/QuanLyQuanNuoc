using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL; // Phải khai báo sử dụng tầng Business Logic

namespace DoAn.NhanVien
{
    public partial class DanhSachHoaDon : Form
    {
        // KHÔNG khai báo SqlConnection hay strCon ở đây nữa!

        public DanhSachHoaDon()
        {
            InitializeComponent();
            this.Load += DanhSachHoaDon_Load;
            // Gán sự kiện click cho GridView
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        private void DanhSachHoaDon_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            HienThiDanhSach(); // Gọi hàm đổ dữ liệu qua BLL
        }

        private void SetupDataGridView()
        {
            // (Giữ nguyên phần cấu hình giao diện của bạn vì nó là việc của GUI)
            dataGridView1.Columns.Clear();
            dataGridView1.BackgroundColor = Color.FromArgb(100, 100, 100);
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 40;

            dataGridView1.Columns.Add("MaHoaDon", "Mã hóa đơn");
            dataGridView1.Columns.Add("NgayLap", "Ngày lập hóa đơn");

            DataGridViewButtonColumn btnDetail = new DataGridViewButtonColumn();
            btnDetail.HeaderText = "Xem chi tiết HĐ";
            btnDetail.Text = "chi tiết";
            btnDetail.Name = "btnChiTiet";
            btnDetail.UseColumnTextForButtonValue = true;
            btnDetail.FlatStyle = FlatStyle.Flat;
            dataGridView1.Columns.Add(btnDetail);
        }

        // HÀM NÀY LÀ ĐIỂM KHÁC BIỆT CHÍNH
        private void HienThiDanhSach()
        {
            try
            {
                // GUI không tự ý mở SQL, mà hỏi BLL lấy bảng hóa đơn về
                // Giả sử bạn có lớp HoaDonBLL.GetList()
                DataTable dt = HoaDonBLL.GetList();

                dataGridView1.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string ngayLap = Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy");
                    dataGridView1.Rows.Add(row["MaHoaDon"], ngayLap);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnChiTiet")
            {
                int maHD = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["MaHoaDon"].Value);

                // Mở Form chi tiết
                FormChiTietHoaDon frm = new FormChiTietHoaDon(maHD);
                frm.ShowDialog();
            }
        }
    }
}