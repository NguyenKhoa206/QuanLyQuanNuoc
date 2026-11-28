using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{

    public class NhanVienDAL
    {
        public static DataTable GetAll()
        {
            DBConnect.Open();

            string sql = "SELECT nv.MaNV, nv.TenNV, nv.GioiTinh, nv.DienThoai, nv.Email, nv.ChucVu,tk.TenDangNhap, tk.MatKhau, tk.VaiTro FROM NhanVien nv LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV";

            SqlDataAdapter da = new SqlDataAdapter(sql, DBConnect.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }

        public static bool Insert(string ten, string gt, string sdt, string email, string chucvu,string user, string pass, string role)
        {
            DBConnect.Open();

            SqlTransaction tran = DBConnect.conn.BeginTransaction();

            try
            {
                // 1. Thêm nhân viên
                string sqlNV = @"INSERT INTO NhanVien(TenNV, GioiTinh, DienThoai, Email, ChucVu)
                         OUTPUT INSERTED.MaNV
                         VALUES(@ten, @gt, @sdt, @email, @cv)";

                SqlCommand cmdNV = new SqlCommand(sqlNV, DBConnect.conn, tran);
                cmdNV.Parameters.AddWithValue("@ten", ten);
                cmdNV.Parameters.AddWithValue("@gt", gt);
                cmdNV.Parameters.AddWithValue("@sdt", sdt);
                cmdNV.Parameters.AddWithValue("@email", email);
                cmdNV.Parameters.AddWithValue("@cv", chucvu);

                int maNV = (int)cmdNV.ExecuteScalar();

                // 2. Thêm tài khoản
                string sqlTK = @"INSERT INTO TaiKhoan(TenDangNhap, MatKhau, VaiTro, MaNV)
                         VALUES(@user, @pass, @role, @manv)";

                SqlCommand cmdTK = new SqlCommand(sqlTK, DBConnect.conn, tran);
                cmdTK.Parameters.AddWithValue("@user", user);
                cmdTK.Parameters.AddWithValue("@pass", pass);
                cmdTK.Parameters.AddWithValue("@role", role);
                cmdTK.Parameters.AddWithValue("@manv", maNV);

                cmdTK.ExecuteNonQuery();

                tran.Commit();
                DBConnect.Close();
                return true;
            }
            catch
            {
                tran.Rollback();
                DBConnect.Close();
                return false;
            }
        }
        public static bool Delete(int MaNV)
        {
            DBConnect.Open();

            string sql = @"
                DELETE FROM TaiKhoan WHERE MaNV = @manv
                DELETE FROM NhanVien WHERE MaNV = @manv";

            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);

            cmd.Parameters.AddWithValue("@manv", MaNV);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();

            return kq > 0;
        }
        public static bool Update(int manv, string ten, string gt, string sdt, string email, string chucvu, string user, string pass, string role)
        {
            DBConnect.Open();
            SqlCommand cmd = new SqlCommand(@"UPDATE NhanVien SET TenNV=@ten, GioiTinh=@gt, DienThoai=@dt, Email=@email, ChucVu=@cv WHERE MaNV=@id
                                            UPDATE TaiKhoan SET TenDangNhap=@tk, MatKhau=@mk, VaiTro=@role WHERE MaNV=@id",DBConnect.conn);
            cmd.Parameters.AddWithValue("@id", manv);
            cmd.Parameters.AddWithValue("@ten", ten);
            cmd.Parameters.AddWithValue("@gt", gt);
            cmd.Parameters.AddWithValue("@dt", sdt);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@cv", chucvu);
            cmd.Parameters.AddWithValue("@tk", user);
            cmd.Parameters.AddWithValue("@mk", pass);
            cmd.Parameters.AddWithValue("@role", role);
            int kq=cmd.ExecuteNonQuery();
            DBConnect.Close();
            return kq > 0;
        }
        public static bool KiemTraTrungEmail(string email)
        {
            DBConnect.Open();
            // Đếm số dòng có Email trùng khớp
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE Email = @email";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@email", email);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            DBConnect.Close();

            return count > 0;
        }
        public static bool KiemTraEmailKhac(string email, int maNVHienTai)
        {
            DBConnect.Open();
            // Tìm những dòng có Email này NHƯNG có MaNV khác với người đang sửa
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE Email = @email AND MaNV <> @maNV";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@maNV", maNVHienTai);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            DBConnect.Close();
            return count > 0;
        }
    }
}
