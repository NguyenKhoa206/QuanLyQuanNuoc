using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ChiTietHoaDonDAL
    {
        public static bool Insert(int mahd, int mamon, int soluong, double thanhtien)
        {
            DBConnect.Open();
            string sql = "INSERT INTO ChiTietHoaDon VALUES (@hd,@mon,@sl,@tt)";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@hd", mahd);
            cmd.Parameters.AddWithValue("@mon", mamon);
            cmd.Parameters.AddWithValue("@sl", soluong);
            cmd.Parameters.AddWithValue("@tt", thanhtien);
            int kq = cmd.ExecuteNonQuery();
            DBConnect.Close();
            return kq > 0;
        }
        public static DataTable GetChiTietByMaHD(int maHD)
        {
            DBConnect.Open();
            // JOIN với bảng Mon để lấy TenMon và Gia
            string sql = @"SELECT m.TenMon, ct.SoLuong, m.Gia, ct.ThanhTien 
                           FROM ChiTietHoaDon ct 
                           JOIN Mon m ON ct.MaMon = m.MaMon 
                           WHERE ct.MaHoaDon = @maHD";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@maHD", maHD);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }
    }
}
