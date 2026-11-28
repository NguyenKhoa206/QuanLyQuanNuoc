using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DanhMucBLL
    {
        public static DataTable GetAll()
        {
            return DanhMucDAL.GetAll();
        }

        public static bool Insert(string ten)
        {
            if (string.IsNullOrEmpty(ten))
                return false;

            return DanhMucDAL.Insert(ten);
        }

        public static bool Update(int ma, string ten)
        {
            if (string.IsNullOrEmpty(ten))
                return false;

            return DanhMucDAL.Update(ma, ten);
        }
        public static int XoaDanhMuc(int maDM)
        {
            // Bước 1: Kiểm tra xem có món ăn không
            int soMon = DanhMucDAL.DemSoMonAnTrongDanhMuc(maDM);

            if (soMon > 0)
            {
                return soMon; // Trả về số lượng món ăn để thông báo cho người dùng
            }

            // Bước 2: Nếu không có món nào mới thực hiện xóa
            if (DanhMucDAL.Delete(maDM)) return 0; // 0 nghĩa là xóa thành công

            return -1; // -1 nghĩa là lỗi hệ thống khi xóa
        }

        public static bool Delete(int ma)
        {
            return DanhMucDAL.Delete(ma);
        }
        public static bool KiemTraTrungTenDM(string tenDanhMuc, int maDM = -1)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
                return false;
            return DanhMucDAL.KiemTraTrungTenDM(tenDanhMuc.Trim(), maDM);
        }
    }
}
