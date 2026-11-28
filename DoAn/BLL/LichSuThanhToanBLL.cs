using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class LichSuThanhToanBLL
    {
        public static DataTable GetAll()
        {
            return LichSuThanhToanDAL.GetAll();
        }
        public static DataTable GetReport(DateTime fromDate, DateTime toDate)
        {
            return LichSuThanhToanDAL.GetReport(fromDate, toDate);
        }
    }
}
