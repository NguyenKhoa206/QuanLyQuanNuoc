using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DanhMucDAL
    {
        public static DataTable GetAll()
        {
            DBConnect.Open();

            string sql = "SELECT * FROM DanhMuc";
            SqlDataAdapter da = new SqlDataAdapter(sql, DBConnect.conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            DBConnect.Close();
            return dt;
        }

        public static bool Insert(string ten)
        {
            DBConnect.Open();

            string sql = "INSERT INTO DanhMuc(TenDanhMuc) VALUES(@ten)";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@ten", ten);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();
            return kq > 0;
        }

        public static bool Update(int ma, string ten)
        {
            DBConnect.Open();

            string sql = "UPDATE DanhMuc SET TenDanhMuc=@ten WHERE MaDanhMuc=@ma";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@ma", ma);
            cmd.Parameters.AddWithValue("@ten", ten);

            int kq = cmd.ExecuteNonQuery();

            DBConnect.Close();
            return kq > 0;
        }
        public static int DemSoMonAnTrongDanhMuc(int maDM)
        {
            int count = 0;
            try
            {
                DBConnect.Open();
                // Kiểm tra đúng bảng 'Mon' như trong ảnh thông báo lỗi
                string sql = "SELECT COUNT(*) FROM Mon WHERE MaDanhMuc = @ma";
                SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
                cmd.Parameters.AddWithValue("@ma", maDM);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { 
                count = -1; // Trả về -1 nếu có lỗi truy vấn
            }
            finally { 
                DBConnect.Close(); 
            }
            return count;
        }

        // Hàm xóa cơ bản (vẫn giữ nguyên)
        public static bool Delete(int ma)
        {
            try
            {
                DBConnect.Open();
                string sql = "DELETE FROM DanhMuc WHERE MaDanhMuc=@ma";
                SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                int kq = cmd.ExecuteNonQuery();
                return kq > 0;
            }
            catch (SqlException ex)
            {
                // Thay vì return false, hãy ném lỗi ra ngoài để BLL và GUI xử lý
                throw new Exception("Lỗi SQL: " + ex.Message);
            }
            finally
            {
                DBConnect.Close();
            }
        }
        public static bool KiemTraTrungTenDM(string tenDanhMuc, int maDM = -1)
        {
            DBConnect.Open();

            //LOWER(LTRIM(RTRIM())) để so sánh không phân biệt hoa thường + khoảng trắng
            string sql = "SELECT COUNT(*) FROM DanhMuc WHERE LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(LTRIM(RTRIM(@Ten))) AND MaDanhMuc != @ma";
            SqlCommand cmd = new SqlCommand(sql, DBConnect.conn);
            cmd.Parameters.AddWithValue("@ten", tenDanhMuc);
            cmd.Parameters.AddWithValue("@ma", maDM);

            int kq = Convert.ToInt32(cmd.ExecuteScalar());

            DBConnect.Close();
            return kq > 0;
        }
    }
}
