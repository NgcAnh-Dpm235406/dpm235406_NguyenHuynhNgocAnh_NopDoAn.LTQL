using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DTO
{
    public class PhieuThueDTO
    {
        public int MaPhieu { get; set; }
        public int MaPhong { get; set; }
        public int MaKH { get; set; }
        public DateTime NgayCheckIn { get; set; }
        public DateTime NgayCheckOutDuKien { get; set; }
        public string TrangThai { get; set; } // N'Chưa thanh toán', N'Đã thanh toán',...
    }
}
