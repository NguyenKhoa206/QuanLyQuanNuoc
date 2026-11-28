using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class QuanLyMenuDAL
    {
        public static DataTable GetAll()
        {
            DBConnect.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"SELECT m.MaMon, m.TenMon, m.Gia, m.MaDanhMuc, dm.TenDanhMuc, m.HinhAnh, m.TrangThai
                                                    FROM Mon m
                                                    JOIN DanhMuc dm ON m.MaDanhMuc = dm.MaDanhMuc", DBConnect.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }
        public static bool Insert(string ten, decimal gia, int madm, string hinhanh, bool trangthai)
        {
            DBConnect.Open();

            string sql = @"INSERT INTO Mon(TenMon, Gia, MaDanhMuc, HinhAnh, TrangThai)
                       VALUES(@ten, @gia, @madm, @img, @tt)";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@ten", ten);
            cmd.Parameters.AddWithValue("@gia", gia);
            cmd.Parameters.AddWithValue("@madm", madm);
            cmd.Parameters.AddWithValue("@img", hinhanh);
            cmd.Parameters.AddWithValue("@tt", trangthai);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();
            return kq > 0;
        }
        public static bool Update(int mamon, string ten, decimal gia, int madm, string hinhanh, bool trangthai)
        {
            DBConnect.Open();

            string sql = @"UPDATE Mon 
                       SET TenMon=@ten, Gia=@gia, MaDanhMuc=@madm, 
                           HinhAnh=@img, TrangThai=@tt
                       WHERE MaMon=@id";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@id", mamon);
            cmd.Parameters.AddWithValue("@ten", ten);
            cmd.Parameters.AddWithValue("@gia", gia);
            cmd.Parameters.AddWithValue("@madm", madm);
            cmd.Parameters.AddWithValue("@img", hinhanh);
            cmd.Parameters.AddWithValue("@tt", trangthai);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();
            return kq > 0;
        }

        public static bool Delete(int mamon)
        {
            DBConnect.Open();

            string sql = @"DELETE FROM ChiTietHoaDon WHERE MaMon=@id
                        DELETE FROM Mon WHERE MaMon=@id";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@id", mamon);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();
            return kq > 0;
        }
        public static DataTable Search(string keyword)
        {
            DBConnect.Open();

            string sql = @"SELECT m.MaMon, m.TenMon, m.Gia, m.MaDanhMuc, dm.TenDanhMuc, m.HinhAnh, m.TrangThai
                   FROM Mon m
                   JOIN DanhMuc dm ON m.MaDanhMuc = dm.MaDanhMuc
                   WHERE m.TenMon LIKE @kw OR dm.TenDanhMuc LIKE @kw";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }
        public static DataTable GetByDanhMuc(int maDM)
        {
            DBConnect.Open();

            string sql = @"SELECT * FROM Mon WHERE MaDanhMuc = @maDM AND TrangThai = 1";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@maDM", maDM);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }
        public static bool KiemTraTrungTenMon(string tenMon, int maMon = -1)
        {
            DBConnect.Open() ;

            //LOWER(LTRIM(RTRIM())) để so sánh không phân biệt hoa thường + khoảng trắng
            string sql = "SELECT COUNT(*) FROM Mon WHERE LOWER(LTRIM(RTRIM(TenMon))) = LOWER(LTRIM(RTRIM(@ten))) AND MaMon != @ma";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn); 
            cmd.Parameters.AddWithValue("@ten", tenMon);
            cmd.Parameters.AddWithValue("@ma", maMon);

            int kq = Convert.ToInt32(cmd.ExecuteScalar());

            DBConnect.Close();
            return kq > 0;
        }
    }
}
