using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DoanhThuBLL
    {
        public static DataTable GetAll()
        {
            return DoanhThuDAL.GetAll();
        }

        public static DataTable GetByDate(DateTime from, DateTime to)
        {
            return DoanhThuDAL.GetByDate(from, to);
        }
    }
}
