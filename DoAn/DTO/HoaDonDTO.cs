using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDonDTO
    {
        public int MaHoaDon { get; set; }
        public int MaNV { get; set; }
        public DateTime NgayLap { get; set; }
        public double TongTien { get; set; }
        public string TrangThai { get; set; }
        public string LoaiDon { get; set; }
        public int SoThuTu { get; set; }
    }
}
