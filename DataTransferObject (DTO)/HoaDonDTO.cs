using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaPhieu { get; set; }
        public int MaTK_NguoiLap { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public decimal TongTienPhong { get; set; }
        public decimal TongTienDV { get; set; }
        public decimal TongTienThanhToan { get; set; }
    }
}
