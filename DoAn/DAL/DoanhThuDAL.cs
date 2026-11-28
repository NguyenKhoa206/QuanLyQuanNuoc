using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL
{
    public class DoanhThuDAL
    {
        public static DataTable GetAll()
        {
            DBConnect.Open();

            string sql = @"
                SELECT 
                    NgayLap, 
                    TongTien
                FROM HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                ORDER BY NgayLap";

            SqlDataAdapter da = new SqlDataAdapter(sql, DBConnect.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }
        public static DataTable GetByDate(DateTime from, DateTime to)
        {
            DBConnect.Open();

            string sql = @"
                SELECT 
                    NgayLap, 
                    TongTien
                FROM HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                AND NgayLap BETWEEN @from AND @to
                ORDER BY NgayLap";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }
    }
}
