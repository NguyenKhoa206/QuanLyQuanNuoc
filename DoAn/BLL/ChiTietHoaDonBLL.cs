using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ChiTietHoaDonBLL
    {
        public static bool Insert(int mahd, int mamon, int soluong, double gia)
        {
            if (soluong <= 0)
                return false;
            double thanhtien = soluong * gia;
            return ChiTietHoaDonDAL.Insert(mahd, mamon, soluong, thanhtien);
        }
        public static DataTable GetListChiTiet(int maHD)
        {
            return ChiTietHoaDonDAL.GetChiTietByMaHD(maHD);
        }
    }
}