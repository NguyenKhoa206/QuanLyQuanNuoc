using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TaiKhoanDAL
    {
        // Lấy tất cả
        public static DataTable GetAll()
        {
            DBConnect.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TaiKhoan", DBConnect.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }

        // Đăng nhập
        public static string Login(string user, string pass)
        {
            DBConnect.Open();
            string sql = "SELECT VaiTro FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", pass);
            object result = cmd.ExecuteScalar();
            DBConnect.Close();
            return result != null ? result.ToString() : null;
        }

        // Thêm
        public static bool Insert(string user, string pass, string role, int manv)
        {
            DBConnect.Open();
            string sql = "INSERT INTO TaiKhoan VALUES (@u,@p,@r,@m)";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", pass);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@m", manv);
            int kq = cmd.ExecuteNonQuery();
            DBConnect.Close();
            return kq > 0;
        }


        public static bool CheckOldPassword(string user, string oldPass)
        {
            DBConnect.Open();
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", oldPass);
            int count = (int)cmd.ExecuteScalar();
            DBConnect.Close();
            return count > 0;
        }
        public static bool UpdatePassword(string user, string newPass)
        {
            DBConnect.Open();
            string sql = "UPDATE TaiKhoan SET MatKhau=@p WHERE TenDangNhap=@u";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", newPass);
            int kq = cmd.ExecuteNonQuery();
            DBConnect.Close();
            return kq > 0;
        }

        public static DataTable GetThongTin(string user)
        {
            DBConnect.Open();
            string sql = "SELECT tk.TenDangNhap, nv.TenNV, nv.DienThoai, nv.Email, nv.ChucVu FROM TaiKhoan tk JOIN NhanVien nv ON tk.MaNV = nv.MaNV WHERE tk.TenDangNhap = @u";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@u", user);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DBConnect.Close();
            return dt;
        }
        public static bool KiemTraTrungTaiKhoan(string tenTaiKhoan)
        {
            DBConnect.Open();

            // Dùng COUNT(*) để đếm số dòng có tên tài khoản trùng khớp
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tenTK";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@tenTK", tenTaiKhoan);

            // ExecuteScalar trả về giá trị ở dòng 1, cột 1 của kết quả (chính là con số đếm được)
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            DBConnect.Close();

            // Nếu count > 0 nghĩa là đã có người dùng tên này -> trả về true
            return count > 0;
        }
    }
}