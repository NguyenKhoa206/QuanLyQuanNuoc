using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TaiKhoanBLL
    {
        public static DataTable GetAll()
        {
            return TaiKhoanDAL.GetAll();
        }
        public static string Login(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return null;
            return TaiKhoanDAL.Login(user, pass);
        }
        public static DataTable GetThongTin(string user)
        {
            return TaiKhoanDAL.GetThongTin(user);
        }
        public static bool Insert(string user, string pass, string role, int manv)
        {
            if (user == "" || pass == "")
                return false;
            return TaiKhoanDAL.Insert(user, pass, role, manv);
        }
        public static bool KiemTraTrungTaiKhoan(string tenTaiKhoan)
        {
            if (string.IsNullOrWhiteSpace(tenTaiKhoan))
                return false;

            return TaiKhoanDAL.KiemTraTrungTaiKhoan(tenTaiKhoan);
        }
        public static string DoiMatKhau(string user, string oldPass, string newPass, string confirmPass)
        {
            // 1. Kiểm tra mật khẩu cũ
            if (!TaiKhoanDAL.CheckOldPassword(user, oldPass))
                return "Mật khẩu cũ không đúng";

            // 2. Kiểm tra độ dài
            if (newPass.Length < 6)
                return "Mật khẩu mới phải lớn hơn hoặc bằng 6 ký tự";

            // 3. Không được trùng mật khẩu cũ
            if (oldPass == newPass)
                return "Mật khẩu mới không được trùng mật khẩu cũ";

            // 4. Xác nhận mật khẩu
            if (newPass != confirmPass)
                return "Mật khẩu xác nhận không khớp";

            // 5. Update
            bool kq = TaiKhoanDAL.UpdatePassword(user, newPass);

            return kq ? "Đổi mật khẩu thành công" : "Đổi mật khẩu thất bại";
        }
    }
}
