using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class NhanVienBLL
    {
        public static DataTable GetAll()
        {
            return NhanVienDAL.GetAll();
        }
        public static bool Insert(string ten, string gt, string sdt, string email, string cv, string user, string pass, string role)
        {
            if(string.IsNullOrEmpty(ten)||string.IsNullOrEmpty(gt)||string.IsNullOrEmpty(sdt)|| string.IsNullOrEmpty(email)|| string.IsNullOrEmpty(cv) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(role))
            {
                return false;
            }
            return NhanVienDAL.Insert(ten, gt, sdt, email, cv, user, pass, role);
        }
        public static bool Delete(int manv)
        {
            if (manv < 0)
            {
                return false;
            }
            return NhanVienDAL.Delete(manv);
        }
        public static bool Update(int manv,string ten, string gt, string sdt, string email, string cv, string user, string pass, string role)
        {
            if (manv<0 || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(gt) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(cv) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(role))
            {
                return false;
            }
            return NhanVienDAL.Update(manv, ten, gt, sdt, email, cv, user, pass, role);
        }
        public static bool KiemTraTrungEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return NhanVienDAL.KiemTraTrungEmail(email);
        }
        public static bool KiemTraEmailKhac(string email, int maNV)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return NhanVienDAL.KiemTraEmailKhac(email, maNV);
        }
    }
}
