using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LichSuThanhToanDAL
    {
        public static DataTable GetAll()
        {
            DBConnect.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT ct.MaCTHD, ct.MaHoaDon, m.TenMon, ct.SoLuong, m.Gia,
                       (ct.SoLuong * m.Gia) AS ThanhTien
                FROM ChiTietHoaDon ct
                INNER JOIN Mon m ON ct.MaMon = m.MaMon
                INNER JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon", DBConnect.conn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }
        public static DataTable GetReport(DateTime fromDate, DateTime toDate)
        {
            DBConnect.Open();

            string sql = @"
                SELECT hd.MaHoaDon, hd.NgayLap, m.TenMon, ct.SoLuong, ct.Gia, ct.ThanhTien
                FROM HoaDon hd
                INNER JOIN ChiTietHoaDon ct ON hd.MaHoaDon = ct.MaHoaDon
                INNER JOIN Mon m ON ct.MaMon = m.MaMon
                WHERE hd.NgayLap BETWEEN @from AND @to";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@from", fromDate);
            cmd.Parameters.AddWithValue("@to", toDate);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }
    }
}