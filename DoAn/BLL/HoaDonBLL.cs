using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class HoaDonBLL
    {
        public static DataTable GetList()
        {
            return HoaDonDAL.GetList();
        }
        public static int InsertHoaDon(int maNV, string loaiDon)
        {
            if (maNV <= 0)
                return -1;
            return HoaDonDAL.InsertHoaDon(maNV, loaiDon);
        }
        public static void InsertCTHD(int maHD, int maMon, int sl, decimal gia)
        {
            HoaDonDAL.InsertCTHD(maHD, maMon, sl, gia);
        }

        public static void UpdateTongTien(int maHD, decimal tongTien)
        {
            HoaDonDAL.UpdateTongTien(maHD, tongTien);
        }
    }
}