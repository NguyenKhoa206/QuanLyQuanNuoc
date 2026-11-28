using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietViewDTO
    {
        public int MaHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
        public double Gia { get; set; }
        public double ThanhTien { get; set; }
    }
}
