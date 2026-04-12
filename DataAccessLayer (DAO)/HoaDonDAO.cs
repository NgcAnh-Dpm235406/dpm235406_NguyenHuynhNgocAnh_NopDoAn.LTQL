using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKS1.DAO
{
    public class HoaDonDao
    {
        public static DataTable LayDanhSach()
        {
            // Tên cột sau AS phải khớp với DataPropertyName trong Design
            string sql = @"SELECT HD.MaHD, P.TenPhong, KH.HoTen, HD.NgayThanhToan, 
                                 HD.TongTienPhong, HD.TongTienDV, HD.TongTienThanhToan
                          FROM HoaDon HD
                          LEFT JOIN PhieuThue PT ON HD.MaPhieu = PT.MaPhieu
                          LEFT JOIN Phong P ON PT.MaPhong = P.MaPhong
                          LEFT JOIN KhachHang KH ON PT.MaKH = KH.MaKH";
            return DataProvider.TruyVanLayDuLieu(sql);
        }
    }
}
