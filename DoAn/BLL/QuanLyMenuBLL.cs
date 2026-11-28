using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class QuanLyMenuBLL
    {
        public static DataTable GetAll()
        {
            return QuanLyMenuDAL.GetAll();
        }

        public static bool Insert(string ten, decimal gia, int madm, string hinhanh, bool trangthai)
        {
            if (string.IsNullOrEmpty(ten) || gia <= 0)
                return false;

            return QuanLyMenuDAL.Insert(ten, gia, madm, hinhanh, trangthai);
        }

        public static bool Update(int id, string ten, decimal gia, int madm, string hinhanh, bool trangthai)
        {
            return QuanLyMenuDAL.Update(id, ten, gia, madm, hinhanh, trangthai);
        }

        public static bool Delete(int id)
        {
            return QuanLyMenuDAL.Delete(id);
        }
        public static DataTable Search(string keyword)
        {
            return QuanLyMenuDAL.Search(keyword);
        }
        public static DataTable GetByDanhMuc(int maDM)
        {
            return QuanLyMenuDAL.GetByDanhMuc(maDM);
        }
        public static bool KiemTraTrungTenMon(string tenMon, int maMon = -1)
        {
            if (string.IsNullOrWhiteSpace(tenMon))
                return false;
            return QuanLyMenuDAL.KiemTraTrungTenMon(tenMon.Trim(), maMon);
        }
    }
}
