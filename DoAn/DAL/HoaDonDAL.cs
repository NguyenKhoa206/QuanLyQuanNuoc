using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class HoaDonDAL
    {
        public static DataTable GetList()
        {
            DBConnect.Open();
            string sql = "SELECT MaHoaDon, NgayLap FROM HoaDon";
            SqlDataAdapter da = new SqlDataAdapter(sql, DBConnect.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }
        public static int InsertHoaDon(int maNV, string loaiDon)
        {
            DBConnect.Open();
            // SQL tự tìm số thứ tự lớn nhất trong ngày hiện tại và +1
            string sql = @"
                DECLARE @NextSTT INT;
                SELECT @NextSTT = ISNULL(MAX(SoThuTu), 0) + 1 
                FROM HoaDon 
                WHERE CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE);

                INSERT INTO HoaDon (MaNV, TrangThai, LoaiDon, SoThuTu, TongTien, NgayLap)
                OUTPUT INSERTED.MaHoaDon
                VALUES (@nv, N'Đã thanh toán', @loai, @NextSTT, 0, GETDATE())";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@nv", maNV);
            cmd.Parameters.AddWithValue("@loai", loaiDon);

            int maHD = (int)cmd.ExecuteScalar();
            DBConnect.Close();
            return maHD;
        }
        public static void InsertCTHD(int maHD, int maMon, int soLuong, decimal gia)
        {
            DBConnect.Open();

            string sql = @"INSERT INTO ChiTietHoaDon(MaHoaDon, MaMon, SoLuong, Gia, ThanhTien)
                   VALUES(@hd, @mon, @sl, @gia, @tt)";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@hd", maHD);
            cmd.Parameters.AddWithValue("@mon", maMon);
            cmd.Parameters.AddWithValue("@sl", soLuong);
            cmd.Parameters.AddWithValue("@gia", gia);
            cmd.Parameters.AddWithValue("@tt", soLuong * gia);

            cmd.ExecuteNonQuery();
            DBConnect.Close();
        }
        public static void UpdateTongTien(int maHD, decimal tongTien)
        {
            DBConnect.Open();

            string sql = @"UPDATE HoaDon SET TongTien = @tt WHERE MaHoaDon = @id";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@tt", tongTien);
            cmd.Parameters.AddWithValue("@id", maHD);

            cmd.ExecuteNonQuery();

            DBConnect.Close();
        }
    }
}
